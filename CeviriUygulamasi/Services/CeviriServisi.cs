using System.Diagnostics;
using System.Net;
using System.Text.Json;
using CeviriUygulamasi.Models;

namespace CeviriUygulamasi.Services;

/// <summary>
/// Çeviri işini kapsülleyen servis: MyMemory web servisine (https://mymemory.translated.net)
/// HttpClient ile asenkron istek atar, dönen JSON cevabını System.Text.Json ile çözümler.
/// Anahtarsız (ücretsiz) bir API olduğu için kaynak koda gömülü bir gizli bilgi yoktur.
/// Teknik hataların hepsi kullanıcıya gösterilebilir <see cref="CeviriHatasi"/> olarak dışarı verilir.
/// </summary>
public class CeviriServisi : IDisposable
{
    /// <summary>MyMemory tek istekte en fazla 500 bayt (yaklaşık 500 karakter) kabul eder.</summary>
    public const int EnFazlaKarakter = 500;

    private const string ServisAdresi = "https://api.mymemory.translated.net/get";

    private readonly HttpClient _http;
    private readonly bool _httpBizim;

    /// <param name="http">
    /// Testlerde sahte bir HttpClient verilebilir. Verilmezse 15 saniye zaman aşımlı yeni bir istemci kurulur.
    /// </param>
    public CeviriServisi(HttpClient? http = null)
    {
        _httpBizim = http == null;
        _http = http ?? new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
    }

    /// <summary>
    /// Metni kaynak dilden hedef dile çevirir. İstek arka planda beklenir; arayüz iş parçacığı bloklanmaz.
    /// </summary>
    /// <exception cref="CeviriHatasi">Girdi geçersiz, ağ/servis hatası veya cevap okunamadı.</exception>
    /// <exception cref="OperationCanceledException">Kullanıcı <paramref name="iptal"/> ile isteği iptal etti.</exception>
    public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default)
    {
        GirdiyiDenetle(metin, kaynak, hedef);
        metin = metin.Trim();

        var adres = AdresOlustur(metin, kaynak, hedef);
        var saat = Stopwatch.StartNew();
        string json;

        try
        {
            using var cevap = await _http.GetAsync(adres, iptal).ConfigureAwait(false);
            if (!cevap.IsSuccessStatusCode)
            {
                throw new CeviriHatasi(
                    $"Çeviri servisi hata döndürdü (HTTP {(int)cevap.StatusCode}). Biraz sonra tekrar deneyin.");
            }

            json = await cevap.Content.ReadAsStringAsync(iptal).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested)
        {
            throw; // kullanıcı iptal etti: hata değil, çağıran taraf kendisi karar verir
        }
        catch (OperationCanceledException ex)
        {
            // iptal istenmediği halde iptal oldu: HttpClient zaman aşımı
            throw new CeviriHatasi("Çeviri servisi zamanında cevap vermedi. Bağlantınızı kontrol edip tekrar deneyin.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriHatasi(
                "Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
        }
        catch (IOException ex)
        {
            throw new CeviriHatasi("Servisle bağlantı kesildi. Lütfen tekrar deneyin.", ex);
        }

        var ceviri = CevabiCozumle(json);
        saat.Stop();
        return new CeviriSonucu(metin, ceviri, kaynak, hedef, DateTime.Now, saat.Elapsed);
    }

    /// <summary>İstek göndermeden önce girdiyi denetler; geçersizse anlaşılır bir hata verir.</summary>
    public static void GirdiyiDenetle(string? metin, Dil? kaynak, Dil? hedef)
    {
        if (kaynak == null || hedef == null)
            throw new CeviriHatasi("Lütfen kaynak ve hedef dili seçin.");
        if (string.IsNullOrWhiteSpace(metin))
            throw new CeviriHatasi("Çevrilecek bir metin yazın.");
        if (metin.Trim().Length > EnFazlaKarakter)
            throw new CeviriHatasi(
                $"Metin çok uzun ({metin.Trim().Length} karakter). Tek seferde en fazla {EnFazlaKarakter} karakter çevrilebilir.");
        if (string.Equals(kaynak.Kod, hedef.Kod, StringComparison.OrdinalIgnoreCase))
            throw new CeviriHatasi("Kaynak ve hedef dil aynı. Farklı iki dil seçin.");
    }

    /// <summary>İstek adresini kurar. Metin ve dil çifti adrese uygun biçimde kodlanır.</summary>
    public static string AdresOlustur(string metin, Dil kaynak, Dil hedef) =>
        $"{ServisAdresi}?q={Uri.EscapeDataString(metin)}&langpair={Uri.EscapeDataString($"{kaynak.Kod}|{hedef.Kod}")}";

    /// <summary>
    /// MyMemory cevabından çeviri metnini çıkarır. Örnek cevap:
    /// {"responseData":{"translatedText":"Merhaba dünya"},"responseStatus":200,...}
    /// Hatalı durumlarda "responseStatus" sayı yerine yazı olarak gelebilir (ör. "403"); ikisi de desteklenir.
    /// </summary>
    public static string CevabiCozumle(string json)
    {
        try
        {
            using var belge = JsonDocument.Parse(json);
            var kok = belge.RootElement;
            if (kok.ValueKind != JsonValueKind.Object)
                throw new CeviriHatasi("Servisten gelen cevap beklenen biçimde değil.");

            var durum = kok.TryGetProperty("responseStatus", out var d) ? DurumKodunuOku(d) : 200;
            var ayrinti = kok.TryGetProperty("responseDetails", out var a) && a.ValueKind == JsonValueKind.String
                ? a.GetString() ?? ""
                : "";

            if (durum != 200)
            {
                throw new CeviriHatasi(durum == 429
                    ? "Çok fazla istek gönderildi. Birkaç dakika bekleyip tekrar deneyin."
                    : $"Servis çeviriyi yapamadı (kod {durum}). {ayrinti}".Trim());
            }

            if (!kok.TryGetProperty("responseData", out var veri) || veri.ValueKind != JsonValueKind.Object ||
                !veri.TryGetProperty("translatedText", out var t) || t.ValueKind != JsonValueKind.String)
            {
                throw new CeviriHatasi("Servisin cevabında çeviri bulunamadı.");
            }

            // Servis bazen &#39; gibi HTML karakter kodları döndürür; okunur hale getiriyoruz.
            var metin = WebUtility.HtmlDecode(t.GetString() ?? "").Trim();

            if (metin.StartsWith("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase))
                throw new CeviriHatasi("Ücretsiz günlük çeviri kotası doldu. Daha sonra tekrar deneyin.");
            if (metin.Length == 0)
                throw new CeviriHatasi("Servis boş bir çeviri döndürdü.");

            return metin;
        }
        catch (JsonException ex)
        {
            throw new CeviriHatasi("Servisten gelen cevap okunamadı (geçersiz JSON).", ex);
        }
    }

    private static int DurumKodunuOku(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.Number when e.TryGetInt32(out var n) => n,
        JsonValueKind.String when int.TryParse(e.GetString(), out var n) => n,
        _ => 0
    };

    public void Dispose()
    {
        if (_httpBizim)
            _http.Dispose();
        GC.SuppressFinalize(this);
    }
}
