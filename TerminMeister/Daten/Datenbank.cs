using Microsoft.Data.Sqlite;

namespace TerminMeister.Daten;

// Öffnet die SQLite-Datei und legt sie beim ersten Start an
public class Datenbank
{
    private readonly string verbindung;

    public static string StandardPfad { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "TerminMeister", "termine.db");

    public Datenbank(string pfad)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(pfad))!);
        verbindung = new SqliteConnectionStringBuilder { DataSource = pfad, ForeignKeys = true }.ToString();

        using var offen = Oeffnen();
        using var befehl = offen.CreateCommand();
        befehl.CommandText = """
            CREATE TABLE IF NOT EXISTS benutzer (
                id       INTEGER PRIMARY KEY,
                name     TEXT NOT NULL UNIQUE COLLATE NOCASE,
                passwort TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS termine (
                id          INTEGER PRIMARY KEY,
                benutzer_id INTEGER NOT NULL REFERENCES benutzer(id) ON DELETE CASCADE,
                kategorie   INTEGER NOT NULL,
                kontakt     TEXT NOT NULL,
                email       TEXT NOT NULL,
                adresse     TEXT NOT NULL,
                zusatz      TEXT NOT NULL,
                beginn      TEXT NOT NULL
            );
            CREATE INDEX IF NOT EXISTS termine_benutzer_beginn ON termine (benutzer_id, beginn);
            """;
        befehl.ExecuteNonQuery();
    }

    public SqliteConnection Oeffnen()
    {
        var offen = new SqliteConnection(verbindung);
        offen.Open();
        return offen;
    }
}
