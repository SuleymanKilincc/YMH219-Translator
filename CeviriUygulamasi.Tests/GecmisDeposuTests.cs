using CeviriUygulamasi.Models;
using CeviriUygulamasi.Services;

namespace CeviriUygulamasi.Tests;

public class GecmisDeposuTests : IDisposable
{
    private readonly string _klasor = Path.Combine(Path.GetTempPath(), "ceviri-test-" + Guid.NewGuid().ToString("N"));

    private string Dosya(string ad) => Path.Combine(_klasor, ad);

    private static CeviriSonucu Ornek(string metin, string ceviri) =>
        new(metin, ceviri, DilListesi.Turkce, DilListesi.Ingilizce, new DateTime(2026, 12, 12, 10, 30, 0), TimeSpan.FromMilliseconds(420));

    public void Dispose()
    {
        if (Directory.Exists(_klasor))
            Directory.Delete(_klasor, true);
    }

    [Fact]
    public void Yeni_kayit_listenin_basina_eklenir()
    {
        var depo = new GecmisDeposu(Dosya("g.json"));
        depo.Ekle(Ornek("bir", "one"));
        depo.Ekle(Ornek("iki", "two"));

        Assert.Equal("iki", depo.Kayitlar[0].KaynakMetin);
        Assert.Equal(2, depo.Kayitlar.Count);
    }

    [Fact]
    public void Kayit_sayisi_en_fazla_sinirda_kalir()
    {
        var depo = new GecmisDeposu(Dosya("g.json"));
        for (var i = 0; i < GecmisDeposu.EnFazlaKayit + 25; i++)
            depo.Ekle(Ornek("m" + i, "c" + i));

        Assert.Equal(GecmisDeposu.EnFazlaKayit, depo.Kayitlar.Count);
        Assert.Equal("m" + (GecmisDeposu.EnFazlaKayit + 24), depo.Kayitlar[0].KaynakMetin); // en yeni korunur
    }

    [Fact]
    public void Kaydedilen_gecmis_tekrar_yuklenebilir()
    {
        var yol = Dosya("g.json");
        var depo = new GecmisDeposu(yol);
        depo.Ekle(Ornek("merhaba", "hello"));
        depo.Kaydet();

        var yeni = new GecmisDeposu(yol);
        yeni.Yukle();

        var k = Assert.Single(yeni.Kayitlar);
        Assert.Equal("merhaba", k.KaynakMetin);
        Assert.Equal("hello", k.CeviriMetni);
        Assert.Equal("tr", k.KaynakDil.Kod);
        Assert.Equal("İngilizce", k.HedefDil.Ad);
    }

    [Fact]
    public void Dosya_yoksa_bos_baslar()
    {
        var depo = new GecmisDeposu(Dosya("yok.json"));
        depo.Yukle();
        Assert.Empty(depo.Kayitlar);
    }

    [Fact]
    public void Bozuk_dosya_anlasilir_hata_verir_ve_bos_kalir()
    {
        Directory.CreateDirectory(_klasor);
        File.WriteAllText(Dosya("bozuk.json"), "{ bu json degil");

        var depo = new GecmisDeposu(Dosya("bozuk.json"));
        var hata = Assert.Throws<CeviriHatasi>(depo.Yukle);

        Assert.Contains("bozuk", hata.Message);
        Assert.Empty(depo.Kayitlar);
    }

    [Fact]
    public void Csv_ayiraci_ve_tirnak_iceren_metin_dogru_yazilir()
    {
        var depo = new GecmisDeposu(Dosya("g.json"));
        depo.Ekle(Ornek("elma; armut", "apple \"and\" pear"));
        Directory.CreateDirectory(_klasor);

        depo.CsvOlarakKaydet(Dosya("g.csv"));
        var satirlar = File.ReadAllLines(Dosya("g.csv"));

        Assert.Equal("Tarih;Kaynak Dil;Hedef Dil;Metin;Çeviri", satirlar[0].TrimStart('﻿'));
        Assert.Equal("2026-12-12 10:30:00;Türkçe;İngilizce;\"elma; armut\";\"apple \"\"and\"\" pear\"", satirlar[1]);
    }

    [Fact]
    public void Temizle_gecmisi_bosaltir()
    {
        var depo = new GecmisDeposu(Dosya("g.json"));
        depo.Ekle(Ornek("bir", "one"));
        depo.Temizle();
        Assert.Empty(depo.Kayitlar);
    }
}
