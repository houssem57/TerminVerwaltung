using System.Globalization;
using System.Net.Mail;

namespace TerminMeister.Daten;

// Baut den Link, mit dem das Mailprogramm eine fertige Absage öffnet.
// Die App verschickt selbst nichts und braucht deshalb kein E-Mail-Passwort.
public static class Absage
{
    private static readonly CultureInfo Deutsch = new("de-DE");

    public static bool IstGueltig(string email) =>
        MailAddress.TryCreate(email, out var adresse) && adresse.Address == email;

    public static string MailLink(Termin termin, string absender)
    {
        var tag = termin.Beginn.ToString("dddd, d. MMMM yyyy", Deutsch);
        var uhrzeit = termin.Beginn.ToString("HH:mm", Deutsch);
        var betreff = $"Absage: Termin am {termin.Beginn.ToString("dd.MM.yyyy", Deutsch)} um {uhrzeit} Uhr";
        var text = $"Guten Tag,\r\n\r\nleider muss ich den Termin am {tag} um {uhrzeit} Uhr absagen.\r\n\r\n"
                 + $"Mit freundlichen Grüßen\r\n{absender}";

        return $"mailto:{Uri.EscapeDataString(termin.Email)}"
             + $"?subject={Uri.EscapeDataString(betreff)}&body={Uri.EscapeDataString(text)}";
    }
}
