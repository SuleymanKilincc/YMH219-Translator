namespace CeviriUygulamasi.Models;

/// <summary>Tamamlanmış bir çevirinin kaydı. Hem ekranda hem de çeviri geçmişinde kullanılır.</summary>
/// <param name="KaynakMetin">Kullanıcının girdiği metin.</param>
/// <param name="CeviriMetni">Servisin döndürdüğü çeviri.</param>
/// <param name="KaynakDil">Çevrilen dil.</param>
/// <param name="HedefDil">Çevirinin yapıldığı dil.</param>
/// <param name="Zaman">Çevirinin yapıldığı an.</param>
/// <param name="Sure">İsteğin cevaplanma süresi.</param>
public sealed record CeviriSonucu(
    string KaynakMetin,
    string CeviriMetni,
    Dil KaynakDil,
    Dil HedefDil,
    DateTime Zaman,
    TimeSpan Sure);
