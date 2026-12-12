namespace CeviriUygulamasi.Models;

/// <summary>
/// Uygulamanın sunduğu hazır dil listesi (menüden kolay seçim için).
/// Kodlar MyMemory'nin kabul ettiği ISO 639-1 kodlarıdır.
/// </summary>
public static class DilListesi
{
    public static readonly Dil Turkce = new("tr", "Türkçe");
    public static readonly Dil Ingilizce = new("en", "İngilizce");

    public static IReadOnlyList<Dil> Tumu { get; } = new List<Dil>
    {
        Turkce,
        Ingilizce,
        new("de", "Almanca"),
        new("fr", "Fransızca"),
        new("es", "İspanyolca"),
        new("it", "İtalyanca"),
        new("pt", "Portekizce"),
        new("nl", "Felemenkçe"),
        new("ru", "Rusça"),
        new("ar", "Arapça"),
        new("ja", "Japonca"),
        new("ko", "Korece"),
        new("zh-CN", "Çince (Basitleştirilmiş)"),
        new("el", "Yunanca"),
    };

    /// <summary>Koda göre dili bulur; yoksa null döner.</summary>
    public static Dil? Bul(string kod) =>
        Tumu.FirstOrDefault(d => string.Equals(d.Kod, kod, StringComparison.OrdinalIgnoreCase));
}
