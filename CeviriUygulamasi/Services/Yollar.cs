namespace CeviriUygulamasi.Services;

/// <summary>Uygulamanın dosya yolları. Veriler %AppData% altında tutulur; depoya girmez.</summary>
public static class Yollar
{
    public static string AppKlasoru { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-Translator");

    public static string GecmisYolu => Path.Combine(AppKlasoru, "gecmis.json");
}
