using Microsoft.Data.Sqlite;
using TerminMeister.Daten;

namespace TerminMeister.Tests;

public sealed class SpeicherTests : IDisposable
{
    private readonly string pfad = Path.Combine(Path.GetTempPath(), $"terminmeister-{Guid.NewGuid():N}.db");
    private readonly Datenbank datenbank;
    private readonly BenutzerSpeicher benutzer;
    private readonly TerminSpeicher termine;

    public SpeicherTests()
    {
        datenbank = new Datenbank(pfad);
        benutzer = new BenutzerSpeicher(datenbank);
        termine = new TerminSpeicher(datenbank);
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(pfad);
    }

    private Benutzer Neu(string name) => benutzer.Registrieren(name, "geheim123")!;

    private static Termin Beispiel(DateTime beginn, Kategorie kategorie = Kategorie.Arzt) => new()
    {
        Kategorie = kategorie,
        Kontakt = "Dr. O'Neil \"Müller\"",
        Email = "praxis@example.com",
        Adresse = "Hauptstraße 1",
        Zusatz = "Zahnarzt",
        Beginn = beginn
    };

    [Fact]
    public void Anmelden_nur_mit_richtigem_Passwort()
    {
        var anna = Neu("Anna");
        Assert.Equal(anna, benutzer.Anmelden("anna ", "geheim123"));
        Assert.Null(benutzer.Anmelden("Anna", "falsch123"));
        Assert.Null(benutzer.Anmelden("Niemand", "geheim123"));
    }

    [Fact]
    public void Sql_im_Anmeldefeld_umgeht_die_Anmeldung_nicht()
    {
        Neu("Anna");
        Assert.Null(benutzer.Anmelden("' OR '1'='1", "' OR '1'='1"));
        Assert.Null(benutzer.Anmelden("Anna' -- ", "egal"));
    }

    [Fact]
    public void Name_ist_nur_einmal_vergeben()
    {
        Neu("Anna");
        Assert.Null(benutzer.Registrieren("ANNA", "anderes123"));
        Assert.NotNull(benutzer.Anmelden("Anna", "geheim123"));
    }

    [Fact]
    public void Passwort_steht_nicht_im_Klartext_in_der_Datenbank()
    {
        Neu("Anna");
        using var offen = datenbank.Oeffnen();
        using var befehl = offen.CreateCommand();
        befehl.CommandText = "SELECT passwort FROM benutzer";
        Assert.DoesNotContain("geheim123", (string)befehl.ExecuteScalar()!);
        Assert.NotEqual(Passwort.Hashen("geheim123"), Passwort.Hashen("geheim123"));
    }

    [Fact]
    public void Termin_speichern_aendern_und_loeschen()
    {
        var anna = Neu("Anna");
        var termin = Beispiel(new DateTime(2030, 5, 2, 9, 30, 0));
        termine.Speichern(anna, termin);

        var geladen = Assert.Single(termine.Laden(anna));
        Assert.Equivalent(termin, geladen);

        geladen.Kontakt = "Praxis Nord";
        geladen.Beginn = new DateTime(2030, 5, 3, 14, 0, 0);
        termine.Speichern(anna, geladen);
        Assert.Equivalent(geladen, Assert.Single(termine.Laden(anna)));

        termine.Loeschen(anna, geladen.Id);
        Assert.Empty(termine.Laden(anna));
    }

    [Fact]
    public void Benutzer_sehen_und_aendern_nur_eigene_Termine()
    {
        var anna = Neu("Anna");
        var ben = Neu("Ben");
        var termin = Beispiel(new DateTime(2030, 1, 1));
        termine.Speichern(anna, termin);

        Assert.Empty(termine.Laden(ben));
        termine.Loeschen(ben, termin.Id);
        Assert.Throws<InvalidOperationException>(() => termine.Speichern(ben, termin));
        Assert.Single(termine.Laden(anna));
    }

    [Fact]
    public void Laden_filtert_und_sortiert_nach_Beginn()
    {
        var anna = Neu("Anna");
        termine.Speichern(anna, Beispiel(new DateTime(2030, 10, 1, 8, 0, 0), Kategorie.Amt));
        termine.Speichern(anna, Beispiel(new DateTime(2030, 2, 1, 18, 0, 0)));
        termine.Speichern(anna, Beispiel(new DateTime(2029, 12, 31, 23, 59, 0)));

        Assert.Equal([2029, 2030, 2030], termine.Laden(anna).Select(t => t.Beginn.Year));
        Assert.Equal([2, 10], termine.Laden(anna, ab: new DateTime(2030, 1, 1)).Select(t => t.Beginn.Month));
        Assert.Equal(Kategorie.Amt, Assert.Single(termine.Laden(anna, Kategorie.Amt)).Kategorie);
    }

    [Fact]
    public void Daten_bleiben_nach_einem_Neustart_erhalten()
    {
        termine.Speichern(Neu("Anna"), Beispiel(new DateTime(2030, 1, 1)));
        var neu = new Datenbank(pfad);
        var anna = new BenutzerSpeicher(neu).Anmelden("Anna", "geheim123");
        Assert.Single(new TerminSpeicher(neu).Laden(anna!));
    }
}
