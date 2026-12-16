using TerminMeister.Daten;

namespace TerminMeister.Forms;

// Anmelden und Registrieren in einem Fenster
public class AnmeldeForm : Form
{
    private readonly BenutzerSpeicher speicher;
    private bool registrieren;

    private readonly Label titel = new() { AutoSize = true, Font = Stil.Titel, ForeColor = Stil.Text, Margin = new Padding(0, 0, 0, 6) };
    private readonly TextBox name = Stil.Breit(new TextBox { MaxLength = 50 });
    private readonly TextBox passwort = Stil.Breit(new TextBox { UseSystemPasswordChar = true });
    private readonly Label wiederholungText = Stil.Beschriftung("Passwort wiederholen");
    private readonly TextBox wiederholung = Stil.Breit(new TextBox { UseSystemPasswordChar = true });
    private readonly CheckBox anzeigen = new() { Text = "Passwort anzeigen", AutoSize = true, ForeColor = Stil.TextLeise, Margin = new Padding(0, 8, 0, 0) };
    private readonly Label fehler = new() { AutoSize = true, ForeColor = Stil.Fehler, Margin = new Padding(0, 8, 0, 0), Visible = false };
    private readonly Button weiter = Stil.Knopf("", wichtig: true);
    private readonly LinkLabel wechseln = new() { AutoSize = true, LinkColor = Stil.Akzent, ActiveLinkColor = Stil.AkzentHover, Margin = new Padding(0, 14, 0, 0) };

    public Benutzer? Benutzer { get; private set; }

    public AnmeldeForm(BenutzerSpeicher speicher)
    {
        this.speicher = speicher;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "TerminMeister";
        BackColor = Color.White;
        ClientSize = new Size(680, 430);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        weiter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        weiter.Margin = new Padding(0, 16, 0, 0);
        weiter.Click += (_, _) => Absenden();
        AcceptButton = weiter;
        wechseln.LinkClicked += (_, _) => ModusSetzen(!registrieren);
        anzeigen.CheckedChanged += (_, _) =>
            passwort.UseSystemPasswordChar = wiederholung.UseSystemPasswordChar = !anzeigen.Checked;

        var formular = new Panel { Dock = DockStyle.Fill, Padding = new Padding(44, 36, 44, 20) };
        formular.Controls.Add(Stil.Spalte(
            titel,
            Stil.Beschriftung("Benutzername"), name,
            Stil.Beschriftung("Passwort"), passwort,
            wiederholungText, wiederholung,
            anzeigen, fehler, weiter, wechseln));

        Controls.Add(formular);
        Controls.Add(Markenflaeche());
        ModusSetzen(false);
        ResumeLayout(true);
    }

    private static Panel Markenflaeche()
    {
        var bilder = new TableLayoutPanel { ColumnCount = 2, RowCount = 2, AutoSize = true, Margin = new Padding(0, 24, 0, 0) };
        foreach (var kategorie in Enum.GetValues<Kategorie>())
        {
            bilder.Controls.Add(new PictureBox
            {
                Image = Stil.Bild(kategorie.ToString()),
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(72, 72),
                Margin = new Padding(0, 0, 16, 16)
            });
        }

        var flaeche = new Panel { Dock = DockStyle.Left, Width = 270, BackColor = Stil.Dunkel, Padding = new Padding(36, 36, 20, 20) };
        flaeche.Controls.Add(Stil.Spalte(
            new Label { Text = "TerminMeister", Font = Stil.Titel, ForeColor = Color.White, AutoSize = true, Margin = Padding.Empty },
            new Label
            {
                Text = "Arzt, Arbeit, Familie und Amt: alle Termine an einem Ort.",
                ForeColor = Color.FromArgb(196, 206, 224),
                AutoSize = true,
                MaximumSize = new Size(200, 0),
                Margin = new Padding(0, 8, 0, 0)
            },
            bilder));
        return flaeche;
    }

    public void ModusSetzen(bool neu)
    {
        registrieren = neu;
        titel.Text = neu ? "Registrieren" : "Anmelden";
        weiter.Text = neu ? "Konto erstellen" : "Anmelden";
        wechseln.Text = neu ? "Schon registriert? Anmelden" : "Noch kein Konto? Registrieren";
        wiederholungText.Visible = wiederholung.Visible = neu;
        passwort.Clear();
        wiederholung.Clear();
        FehlerZeigen(null);
        ActiveControl = name;
    }

    private void Absenden()
    {
        if (Pruefen() is { } meldung)
        {
            FehlerZeigen(meldung);
            return;
        }

        Benutzer = registrieren
            ? speicher.Registrieren(name.Text, passwort.Text)
            : speicher.Anmelden(name.Text, passwort.Text);

        if (Benutzer == null)
        {
            FehlerZeigen(registrieren
                ? "Dieser Benutzername ist schon vergeben."
                : "Benutzername oder Passwort ist falsch.");
            return;
        }
        DialogResult = DialogResult.OK;
    }

    private string? Pruefen()
    {
        if (string.IsNullOrWhiteSpace(name.Text)) return "Bitte einen Benutzernamen eingeben.";
        if (passwort.Text == "") return "Bitte ein Passwort eingeben.";
        if (!registrieren) return null;
        if (passwort.Text.Length < BenutzerSpeicher.MindestLaenge)
            return $"Das Passwort braucht mindestens {BenutzerSpeicher.MindestLaenge} Zeichen.";
        return passwort.Text == wiederholung.Text ? null : "Die Passwörter sind nicht gleich.";
    }

    private void FehlerZeigen(string? meldung)
    {
        fehler.Text = meldung ?? "";
        fehler.Visible = meldung != null;
    }
}
