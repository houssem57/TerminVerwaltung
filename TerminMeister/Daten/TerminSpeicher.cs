using System.Globalization;
using Microsoft.Data.Sqlite;

namespace TerminMeister.Daten;

// Jede Abfrage ist auf den angemeldeten Benutzer begrenzt
public class TerminSpeicher(Datenbank datenbank)
{
    // Sortiert als Text genauso wie als Datum
    private const string Zeitformat = "yyyy-MM-dd HH:mm";

    public List<Termin> Laden(Benutzer benutzer, Kategorie? kategorie = null, DateTime? ab = null)
    {
        using var offen = datenbank.Oeffnen();
        using var befehl = offen.CreateCommand();
        befehl.CommandText = """
            SELECT id, kategorie, kontakt, email, adresse, zusatz, beginn
            FROM termine
            WHERE benutzer_id = $benutzer
              AND ($kategorie IS NULL OR kategorie = $kategorie)
              AND ($ab IS NULL OR beginn >= $ab)
            ORDER BY beginn, id
            """;
        befehl.Parameters.AddWithValue("$benutzer", benutzer.Id);
        befehl.Parameters.AddWithValue("$kategorie", kategorie is { } k ? (int)k : DBNull.Value);
        befehl.Parameters.AddWithValue("$ab", ab is { } zeit ? AlsText(zeit) : DBNull.Value);

        var termine = new List<Termin>();
        using var zeile = befehl.ExecuteReader();
        while (zeile.Read())
        {
            termine.Add(new Termin
            {
                Id = zeile.GetInt64(0),
                Kategorie = (Kategorie)zeile.GetInt32(1),
                Kontakt = zeile.GetString(2),
                Email = zeile.GetString(3),
                Adresse = zeile.GetString(4),
                Zusatz = zeile.GetString(5),
                Beginn = DateTime.ParseExact(zeile.GetString(6), Zeitformat, CultureInfo.InvariantCulture)
            });
        }
        return termine;
    }

    // Legt den Termin an, wenn er noch keine Id hat, sonst wird er geändert
    public void Speichern(Benutzer benutzer, Termin termin)
    {
        using var offen = datenbank.Oeffnen();
        using var befehl = offen.CreateCommand();
        befehl.CommandText = termin.Id == 0
            ? """
              INSERT INTO termine (benutzer_id, kategorie, kontakt, email, adresse, zusatz, beginn)
              VALUES ($benutzer, $kategorie, $kontakt, $email, $adresse, $zusatz, $beginn)
              RETURNING id
              """
            : """
              UPDATE termine
              SET kategorie = $kategorie, kontakt = $kontakt, email = $email,
                  adresse = $adresse, zusatz = $zusatz, beginn = $beginn
              WHERE id = $id AND benutzer_id = $benutzer
              RETURNING id
              """;
        befehl.Parameters.AddWithValue("$id", termin.Id);
        befehl.Parameters.AddWithValue("$benutzer", benutzer.Id);
        befehl.Parameters.AddWithValue("$kategorie", (int)termin.Kategorie);
        befehl.Parameters.AddWithValue("$kontakt", termin.Kontakt);
        befehl.Parameters.AddWithValue("$email", termin.Email);
        befehl.Parameters.AddWithValue("$adresse", termin.Adresse);
        befehl.Parameters.AddWithValue("$zusatz", termin.Zusatz);
        befehl.Parameters.AddWithValue("$beginn", AlsText(termin.Beginn));

        termin.Id = befehl.ExecuteScalar() as long?
            ?? throw new InvalidOperationException("Diesen Termin gibt es nicht mehr.");
    }

    public void Loeschen(Benutzer benutzer, long id)
    {
        using var offen = datenbank.Oeffnen();
        using var befehl = offen.CreateCommand();
        befehl.CommandText = "DELETE FROM termine WHERE id = $id AND benutzer_id = $benutzer";
        befehl.Parameters.AddWithValue("$id", id);
        befehl.Parameters.AddWithValue("$benutzer", benutzer.Id);
        befehl.ExecuteNonQuery();
    }

    private static string AlsText(DateTime zeit) => zeit.ToString(Zeitformat, CultureInfo.InvariantCulture);
}
