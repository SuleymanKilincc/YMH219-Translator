# YMH219 – Çok Dilli Çeviri Uygulaması (API)

Kullanıcının girdiği metni, bir **çeviri web servisine (API) bağlanarak** başka bir dile çeviren Windows Forms uygulaması.
İstek **HttpClient** ile **asenkron** (`async/await`) gönderilir, böylece istek sürerken pencere donmaz;
servisin döndürdüğü **JSON** cevabı **System.Text.Json** ile çözümlenir. Ağ ve servis hataları kullanıcıya anlaşılır
bir mesajla bildirilir, uygulama kapanmaz.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

## Ekran görüntüleri

| Açılış | Çeviri yapılmış (geçmiş listesiyle) |
|---|---|
| ![Açılış](docs/screenshots/01-acilis.png) | ![Çeviri](docs/screenshots/02-ceviri.png) |

| İstek sürerken: ilerleme çubuğu, **İptal** açık, pencere donmuyor | Bağlantı kurulamadığında hata mesajı |
|---|---|
| ![Bekleme](docs/screenshots/03-bekleme-iptal.png) | ![Bağlantı hatası](docs/screenshots/04-baglanti-hatasi.png) |

| Metin 500 karakterden uzunsa (istek hiç gönderilmez) |
|---|
| ![Uzun metin](docs/screenshots/05-uzun-metin.png) |

> Bağlantı hatası görüntüsü, isteğin kapalı bir yerel porta yönlendirilmesiyle (gerçek bir `HttpRequestException` oluşturarak)
> alındı. Aynı mesaj internet bağlantısı kesilince de görünür.

## Kullanılan API ve teknolojiler

- **API tercihi: [MyMemory Translation API](https://mymemory.translated.net/doc/spec.php)** – ücretsiz ve **anahtarsız**.
  Bu yüzden kaynak kodda veya depoda API anahtarı / parola yoktur.
- C# / .NET 10, Windows Forms (`net10.0-windows`)
- `HttpClient` (istek), `async/await` + `CancellationToken` (donmayan arayüz, iptal), `System.Text.Json` (JSON çözümleme)
- Ek NuGet paketi yoktur. Testler için **xUnit**.

İstek biçimi: `GET https://api.mymemory.translated.net/get?q=<metin>&langpair=tr|en`

Örnek cevap (kısaltılmış): `{"responseData":{"translatedText":"Hello world"},"responseStatus":200}`

## Kurulum ve çalıştırma

Gereksinim: Windows, [.NET 10 SDK](https://dotnet.microsoft.com/download) (Visual Studio 2026 ile birlikte gelir) ve
**internet bağlantısı** (çeviri için).

**Visual Studio ile:** `Translator.sln` dosyasını açın ve **F5** ile çalıştırın.

**Komut satırından:**

```powershell
git clone https://github.com/SuleymanKilincc/YMH219-Translator.git
cd YMH219-Translator
dotnet run --project CeviriUygulamasi
```

Testleri çalıştırmak için: `dotnet test`

## Kullanım

1. Soldaki listeden **kaynak dili**, sağdaki listeden **hedef dili** seçin (14 hazır dil). **⇄** düğmesi iki dili (ve çeviri
   varsa metni) yer değiştirir.
2. Soldaki kutuya metni yazın; alttaki sayaç `n / 500` gösterir.
3. **Çevir**'e basın (ya da **Ctrl+Enter**). Çeviri sağdaki kutuda görünür, geçen süre altında yazar.
4. İstek sürerken girdiler kilitlenir, durum çubuğunda ilerleme gösterilir; **İptal** isteği durdurur.
5. **Kopyala** çeviriyi panoya alır.
6. **Çeviri geçmişi** listesine her çeviri eklenir; satıra çift tıklayınca ekrana geri gelir.
   **Geçmişi dosyaya kaydet (.csv)** listeyi Excel'de açılabilir bir dosyaya yazar, **Geçmişi temizle** listeyi siler.

Geçmiş `%AppData%\YMH219-Translator\gecmis.json` dosyasında tutulur ve uygulama açılınca yeniden yüklenir.

## Özellikler

- Kaynak/hedef dil seçimi ve metin girişi, hazır dil menüsü
- **Asenkron istek** (pencere donmaz), ilerleme göstergesi, **iptal** düğmesi
- JSON cevabının çözümlenmesi; servisin HTML karakter kodlarının (`&#39;` gibi) düzeltilmesi
- **Çeviri geçmişi:** listeleme, geri yükleme, dosyaya kaydetme (`.json` otomatik, `.csv` isteğe bağlı), temizleme
- Çeviri sonucunu panoya kopyalama
- **Hata yönetimi (uygulama kapanmaz, pencerede kırmızı şeritte anlaşılır mesaj):**
  - boş metin, 500 karakterden uzun metin, kaynak ve hedef dilin aynı olması (istek hiç gönderilmez)
  - internet yok / servise ulaşılamıyor
  - servis zamanında cevap vermiyor (15 sn zaman aşımı)
  - servis HTTP hatası döndürüyor (ör. 503) veya cevapta hata kodu var (ör. geçersiz dil çifti)
  - günlük ücretsiz kota doldu
  - cevap geçerli JSON değil veya çeviri alanı yok
  - geçmiş dosyası bozuk, yazılamıyor ya da pano kullanımda

## Proje yapısı ve sınıf tasarımı

```
CeviriUygulamasi/
├── Models/
│   ├── Dil.cs                # bir dil: ISO kodu + görünen ad (record)
│   ├── DilListesi.cs         # hazır dil listesi
│   └── CeviriSonucu.cs       # tamamlanmış çeviri: metin, çeviri, diller, zaman, süre (record)
├── Services/
│   ├── CeviriServisi.cs      # HttpClient ile API çağrısı + JSON çözümleme (çeviri işi burada kapsüllenir)
│   ├── CeviriHatasi.cs       # kullanıcıya gösterilebilir hata (Exception'dan türer)
│   ├── GecmisDeposu.cs       # geçmişi tutar; .json kaydet/yükle, .csv dışa aktar
│   └── Yollar.cs             # dosya yolları (%AppData% altı)
├── AnaForm.cs                # ekranı yönetir; servisi çağırır, CeviriHatasi'nı yakalayıp gösterir
└── Program.cs
CeviriUygulamasi.Tests/       # xUnit: sahte HttpMessageHandler ile servis ve geçmiş testleri (22 test)
```

Form, `HttpClient`'ı veya JSON'u bilmez; yalnızca `CeviriServisi.CevirAsync(...)` çağırır. Servis, dışarıdan bir
`HttpClient` alabildiği için testlerde gerçek internete çıkmadan her cevap türü (başarı, 503, bozuk JSON, kota,
zaman aşımı, bağlantı yok) denenebilir.

## Bilinen sınırlamalar / geliştirme notları

- MyMemory tek istekte en fazla **500 karakter** çevirir; uzun metin için bölme yapılmadı, kullanıcıya uyarı verilir.
- Anahtarsız kullanımda **günlük ücretsiz kota** vardır; dolunca uygulama bunu bildirir. (Çok daha yüksek kota için
  MyMemory'ye e-posta eklenebilir; e-posta kişisel bilgi olduğu için kodda tutulmadı.)
- Çeviri kalitesi bir insan çevirmeninki gibi değildir; özellikle uzun ve deyimli cümlelerde hatalar olabilir.
- Dil listesi sabit 14 dildir; servis daha fazlasını destekler, listeye `DilListesi.cs` içinden eklenebilir.
- Çevrilen metni sesli okutma yapılmadı (isteğe bağlı geliştirme olarak ileride eklenebilir).

## Öğrenci

- **Ad Soyad:** Süleyman Kılınç
- **Öğrenci No:** 250541031
