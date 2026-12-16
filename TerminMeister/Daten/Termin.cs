namespace TerminMeister.Daten;

// Die Zahlen stehen in der Datenbank: nicht ändern, nur neue anhängen
public enum Kategorie
{
    Arzt = 0,
    Arbeit = 1,
    Familie = 2,
    Amt = 3
}

public class Termin
{
    public long Id { get; set; }
    public Kategorie Kategorie { get; set; }
    public string Kontakt { get; set; } = "";
    public string Email { get; set; } = "";
    public string Adresse { get; set; } = "";

    // Fachgebiet beim Arzt, Position bei der Arbeit, sonst leer
    public string Zusatz { get; set; } = "";

    public DateTime Beginn { get; set; }
}

public static class KategorieTexte
{
    public static string KontaktName(this Kategorie kategorie) => kategorie switch
    {
        Kategorie.Arzt => "Arztpraxis",
        Kategorie.Arbeit => "Ansprechpartner",
        Kategorie.Amt => "Sachbearbeiter",
        _ => "Name"
    };

    // null: Diese Kategorie hat kein Zusatzfeld
    public static string? ZusatzName(this Kategorie kategorie) => kategorie switch
    {
        Kategorie.Arzt => "Fachgebiet",
        Kategorie.Arbeit => "Position",
        _ => null
    };
}
