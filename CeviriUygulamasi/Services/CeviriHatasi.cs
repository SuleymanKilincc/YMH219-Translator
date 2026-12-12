namespace CeviriUygulamasi.Services;

/// <summary>
/// Kullanıcıya olduğu gibi gösterilebilecek hata (internet yok, servis cevap vermedi, metin çok uzun...).
/// Servisler teknik HttpClient / JSON / IO hatalarını yakalayıp bunu fırlatır; form yalnızca bunu yakalar.
/// </summary>
public class CeviriHatasi : Exception
{
    public CeviriHatasi(string mesaj, Exception? icHata = null) : base(mesaj, icHata)
    {
    }
}
