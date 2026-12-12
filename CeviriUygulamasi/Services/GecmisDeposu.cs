using System.Text;
using System.Text.Json;
using CeviriUygulamasi.Models;

namespace CeviriUygulamasi.Services;

/// <summary>
/// Çeviri geçmişini bellekte tutar, JSON dosyasına kaydeder/yükler ve .csv olarak dışa aktarır.
/// En yeni kayıt listenin başındadır.
/// </summary>
public class GecmisDeposu
{
    /// <summary>Geçmişte tutulacak en fazla kayıt; eskiler silinir.</summary>
    public const int EnFazlaKayit = 200;

    private static readonly JsonSerializerOptions JsonAyari = new() { WriteIndented = true };

    private readonly string _dosyaYolu;
    private readonly List<CeviriSonucu> _kayitlar = new();

    public GecmisDeposu(string dosyaYolu)
    {
        _dosyaYolu = dosyaYolu;
    }

    public IReadOnlyList<CeviriSonucu> Kayitlar => _kayitlar;

    /// <summary>Yeni çeviriyi listenin başına ekler.</summary>
    public void Ekle(CeviriSonucu sonuc)
    {
        _kayitlar.Insert(0, sonuc);
        if (_kayitlar.Count > EnFazlaKayit)
            _kayitlar.RemoveRange(EnFazlaKayit, _kayitlar.Count - EnFazlaKayit);
    }

    public void Temizle() => _kayitlar.Clear();

    /// <summary>Dosyadaki geçmişi yükler. Dosya yoksa boş başlar; bozuksa <see cref="CeviriHatasi"/> verir.</summary>
    public void Yukle()
    {
        _kayitlar.Clear();
        if (!File.Exists(_dosyaYolu))
            return;

        try
        {
            var liste = JsonSerializer.Deserialize<List<CeviriSonucu>>(File.ReadAllText(_dosyaYolu, Encoding.UTF8));
            if (liste != null)
                _kayitlar.AddRange(liste.Take(EnFazlaKayit));
        }
        catch (JsonException ex)
        {
            throw new CeviriHatasi("Geçmiş dosyası bozuk olduğu için okunamadı; geçmiş boş başlatıldı.", ex);
        }
        catch (IOException ex)
        {
            throw new CeviriHatasi("Geçmiş dosyası okunamadı: " + ex.Message, ex);
        }
    }

    /// <summary>Geçmişi JSON dosyasına yazar.</summary>
    public void Kaydet()
    {
        try
        {
            var klasor = Path.GetDirectoryName(_dosyaYolu);
            if (!string.IsNullOrEmpty(klasor))
                Directory.CreateDirectory(klasor);
            File.WriteAllText(_dosyaYolu, JsonSerializer.Serialize(_kayitlar, JsonAyari), Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new CeviriHatasi("Geçmiş dosyasına yazılamadı: " + ex.Message, ex);
        }
    }

    /// <summary>
    /// Geçmişi noktalı virgülle ayrılmış .csv dosyasına yazar (Türkçe Excel doğrudan açar).
    /// UTF-8 imzası (BOM) Türkçe karakterlerin bozulmaması için eklenir.
    /// </summary>
    public void CsvOlarakKaydet(string dosyaYolu)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Tarih;Kaynak Dil;Hedef Dil;Metin;Çeviri");
        foreach (var k in _kayitlar)
        {
            sb.AppendLine(string.Join(';',
                k.Zaman.ToString("yyyy-MM-dd HH:mm:ss"),
                CsvHucre(k.KaynakDil.Ad),
                CsvHucre(k.HedefDil.Ad),
                CsvHucre(k.KaynakMetin),
                CsvHucre(k.CeviriMetni)));
        }

        try
        {
            File.WriteAllText(dosyaYolu, sb.ToString(), new UTF8Encoding(true));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new CeviriHatasi("Dosya yazılamadı: " + ex.Message, ex);
        }
    }

    /// <summary>Ayraç, tırnak veya satır sonu içeren metni tırnak içine alır.</summary>
    private static string CsvHucre(string metin)
    {
        if (metin.IndexOfAny([';', '"', '\r', '\n']) < 0)
            return metin;
        return "\"" + metin.Replace("\"", "\"\"") + "\"";
    }
}
