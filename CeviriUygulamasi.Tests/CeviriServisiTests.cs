using System.Net;
using System.Text;
using CeviriUygulamasi.Models;
using CeviriUygulamasi.Services;

namespace CeviriUygulamasi.Tests;

/// <summary>Sahte HttpMessageHandler: gerçek internete çıkmadan servisin her cevaba nasıl tepki verdiğini sınar.</summary>
internal sealed class SahteIsleyici : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _cevap;
    public HttpRequestMessage? SonIstek { get; private set; }

    public SahteIsleyici(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> cevap) => _cevap = cevap;

    public static SahteIsleyici Json(string json, HttpStatusCode kod = HttpStatusCode.OK) =>
        new((_, _) => Task.FromResult(new HttpResponseMessage(kod)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        }));

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken iptal)
    {
        SonIstek = istek;
        return _cevap(istek, iptal);
    }
}

public class CeviriServisiTests
{
    private static readonly Dil Tr = DilListesi.Turkce;
    private static readonly Dil En = DilListesi.Ingilizce;

    private static CeviriServisi ServisKur(SahteIsleyici isleyici) => new(new HttpClient(isleyici));

    [Fact]
    public async Task Basarili_cevapta_ceviri_ve_diller_doner()
    {
        var servis = ServisKur(SahteIsleyici.Json(
            """{"responseData":{"translatedText":"Merhaba dünya","match":1},"responseStatus":200}"""));

        var sonuc = await servis.CevirAsync("Hello world", En, Tr);

        Assert.Equal("Merhaba dünya", sonuc.CeviriMetni);
        Assert.Equal("Hello world", sonuc.KaynakMetin);
        Assert.Equal(En, sonuc.KaynakDil);
        Assert.Equal(Tr, sonuc.HedefDil);
    }

    [Fact]
    public async Task Istek_adresinde_metin_ve_dil_cifti_kodlanir()
    {
        var isleyici = SahteIsleyici.Json("""{"responseData":{"translatedText":"x"},"responseStatus":200}""");

        await ServisKur(isleyici).CevirAsync("Hello & goodbye", En, Tr);

        var adres = isleyici.SonIstek!.RequestUri!.AbsoluteUri;
        Assert.Contains("q=Hello%20%26%20goodbye", adres);
        Assert.Contains("langpair=en%7Ctr", adres);
    }

    [Fact]
    public async Task Html_karakter_kodlari_okunur_hale_getirilir()
    {
        var servis = ServisKur(SahteIsleyici.Json(
            """{"responseData":{"translatedText":"It&#39;s fine"},"responseStatus":200}"""));

        var sonuc = await servis.CevirAsync("Sorun yok", Tr, En);

        Assert.Equal("It's fine", sonuc.CeviriMetni);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Bos_metin_hata_verir(string metin)
    {
        var servis = ServisKur(SahteIsleyici.Json("{}"));
        var hata = await Assert.ThrowsAsync<CeviriHatasi>(() => servis.CevirAsync(metin, Tr, En));
        Assert.Contains("metin", hata.Message);
    }

    [Fact]
    public async Task Cok_uzun_metin_hata_verir()
    {
        var servis = ServisKur(SahteIsleyici.Json("{}"));
        var uzun = new string('a', CeviriServisi.EnFazlaKarakter + 1);
        var hata = await Assert.ThrowsAsync<CeviriHatasi>(() => servis.CevirAsync(uzun, Tr, En));
        Assert.Contains("çok uzun", hata.Message);
    }

    [Fact]
    public async Task Ayni_dil_secilirse_hata_verir()
    {
        var servis = ServisKur(SahteIsleyici.Json("{}"));
        var hata = await Assert.ThrowsAsync<CeviriHatasi>(() => servis.CevirAsync("merhaba", Tr, Tr));
        Assert.Contains("aynı", hata.Message);
    }

    [Fact]
    public async Task Internet_yoksa_anlasilir_hata_verir()
    {
        var servis = ServisKur(new SahteIsleyici((_, _) => throw new HttpRequestException("bağlantı yok")));
        var hata = await Assert.ThrowsAsync<CeviriHatasi>(() => servis.CevirAsync("merhaba", Tr, En));
        Assert.Contains("İnternet bağlantınızı", hata.Message);
        Assert.IsType<HttpRequestException>(hata.InnerException);
    }

    [Fact]
    public async Task Zaman_asiminda_anlasilir_hata_verir()
    {
        // İptal istenmediği halde TaskCanceledException gelirse bu HttpClient zaman aşımıdır.
        var servis = ServisKur(new SahteIsleyici((_, _) => throw new TaskCanceledException("zaman aşımı")));
        var hata = await Assert.ThrowsAsync<CeviriHatasi>(() => servis.CevirAsync("merhaba", Tr, En));
        Assert.Contains("zamanında", hata.Message);
    }

    [Fact]
    public async Task Kullanici_iptal_ederse_OperationCanceledException_gecer()
    {
        using var kaynak = new CancellationTokenSource();
        var servis = ServisKur(new SahteIsleyici(async (_, iptal) =>
        {
            await Task.Delay(Timeout.Infinite, iptal);
            return new HttpResponseMessage();
        }));

        var gorev = servis.CevirAsync("merhaba", Tr, En, kaynak.Token);
        kaynak.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => gorev);
    }

    [Fact]
    public async Task Http_hata_kodu_anlasilir_hata_verir()
    {
        var servis = ServisKur(SahteIsleyici.Json("{}", HttpStatusCode.ServiceUnavailable));
        var hata = await Assert.ThrowsAsync<CeviriHatasi>(() => servis.CevirAsync("merhaba", Tr, En));
        Assert.Contains("503", hata.Message);
    }

    [Fact]
    public async Task Bozuk_json_anlasilir_hata_verir()
    {
        var servis = ServisKur(SahteIsleyici.Json("<html>bakım</html>"));
        var hata = await Assert.ThrowsAsync<CeviriHatasi>(() => servis.CevirAsync("merhaba", Tr, En));
        Assert.Contains("okunamadı", hata.Message);
    }

    [Fact]
    public void Durum_kodu_yazi_olarak_gelirse_de_hata_sayilir()
    {
        var hata = Assert.Throws<CeviriHatasi>(() => CeviriServisi.CevabiCozumle(
            """{"responseData":{"translatedText":""},"responseDetails":"INVALID LANGUAGE PAIR","responseStatus":"403"}"""));
        Assert.Contains("403", hata.Message);
        Assert.Contains("INVALID LANGUAGE PAIR", hata.Message);
    }

    [Fact]
    public void Kota_uyarisi_anlasilir_hata_verir()
    {
        var hata = Assert.Throws<CeviriHatasi>(() => CeviriServisi.CevabiCozumle(
            """{"responseData":{"translatedText":"MYMEMORY WARNING: YOU USED ALL AVAILABLE FREE TRANSLATIONS"},"responseStatus":200}"""));
        Assert.Contains("kota", hata.Message);
    }

    [Fact]
    public void Ceviri_alani_yoksa_hata_verir()
    {
        var hata = Assert.Throws<CeviriHatasi>(() => CeviriServisi.CevabiCozumle("""{"responseStatus":200}"""));
        Assert.Contains("çeviri bulunamadı", hata.Message);
    }
}
