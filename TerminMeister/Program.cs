using System.Globalization;
using TerminMeister.Daten;
using TerminMeister.Forms;

namespace TerminMeister;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = new CultureInfo("de-DE");
        ApplicationConfiguration.Initialize();

        Datenbank datenbank;
        try
        {
            datenbank = new Datenbank(Datenbank.StandardPfad);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Die Datenbank konnte nicht geöffnet werden:\n{Datenbank.StandardPfad}\n\n{ex.Message}",
                "TerminMeister", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var benutzer = new BenutzerSpeicher(datenbank);
        var termine = new TerminSpeicher(datenbank);

        // Nach dem Abmelden geht es zurück zur Anmeldung, beim Schließen endet die App
        while (true)
        {
            using var anmeldung = new AnmeldeForm(benutzer);
            if (anmeldung.ShowDialog() != DialogResult.OK)
                return;

            using var hauptfenster = new HauptForm(termine, anmeldung.Benutzer!);
            Application.Run(hauptfenster);
            if (!hauptfenster.Abgemeldet)
                return;
        }
    }
}
