using Microsoft.Data.Sqlite;

namespace TerminMeister.Daten;

public record Benutzer(long Id, string Name);

public class BenutzerSpeicher(Datenbank datenbank)
{
    public const int MindestLaenge = 8;
    private const int SqliteConstraint = 19;

    // null: Der Name ist schon vergeben
    public Benutzer? Registrieren(string name, string passwort)
    {
        name = name.Trim();
        using var offen = datenbank.Oeffnen();
        using var befehl = offen.CreateCommand();
        befehl.CommandText = "INSERT INTO benutzer (name, passwort) VALUES ($name, $passwort) RETURNING id";
        befehl.Parameters.AddWithValue("$name", name);
        befehl.Parameters.AddWithValue("$passwort", Passwort.Hashen(passwort));
        try
        {
            return new Benutzer((long)befehl.ExecuteScalar()!, name);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == SqliteConstraint)
        {
            return null;
        }
    }

    // null: Name oder Passwort stimmt nicht
    public Benutzer? Anmelden(string name, string passwort)
    {
        using var offen = datenbank.Oeffnen();
        using var befehl = offen.CreateCommand();
        befehl.CommandText = "SELECT id, name, passwort FROM benutzer WHERE name = $name";
        befehl.Parameters.AddWithValue("$name", name.Trim());
        using var zeile = befehl.ExecuteReader();

        return zeile.Read() && Passwort.Pruefen(passwort, zeile.GetString(2))
            ? new Benutzer(zeile.GetInt64(0), zeile.GetString(1))
            : null;
    }
}
