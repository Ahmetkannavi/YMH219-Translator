namespace Translator;

internal sealed record Language(string Code, string Name)
{
    public override string ToString() => Name;
    public bool IsRightToLeft => Code == "ar";

    public static readonly Language[] All =
    [
        new("tr", "Türkçe"), new("en", "İngilizce"), new("ar", "Arapça"),
        new("de", "Almanca"), new("fr", "Fransızca"), new("es", "İspanyolca"),
        new("it", "İtalyanca"), new("pt", "Portekizce"), new("ru", "Rusça"),
        new("ja", "Japonca")
    ];
}
