namespace CeviriUygulamasi.Models;

/// <summary>
/// Çeviri servisinin tanıdığı bir dil: ISO kodu (ör. "tr") ve ekranda görünen ad (ör. "Türkçe").
/// ComboBox içinde doğrudan gösterilebilmesi için ToString() adı döndürür.
/// </summary>
public sealed record Dil(string Kod, string Ad)
{
    public override string ToString() => Ad;
}
