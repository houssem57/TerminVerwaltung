using TerminMeister.Daten;

namespace TerminMeister.Forms;

// Termin anlegen oder bearbeiten
public class TerminForm : Form
{
    private readonly ComboBox kategorie = Stil.Breit(new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
    private readonly Label kontaktText = Stil.Beschriftung("");
    private readonly TextBox kontakt = Stil.Breit(new TextBox { MaxLength = 200 });
    private readonly Label zusatzText = Stil.Beschriftung("");
    private readonly TextBox zusatz = Stil.Breit(new TextBox { MaxLength = 200 });
    private readonly DateTimePicker datum = Stil.Breit(new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy" });
    private readonly DateTimePicker uhrzeit = Stil.Breit(new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "HH:mm", ShowUpDown = true });
    private readonly TextBox adresse = Stil.Breit(new TextBox { MaxLength = 300 });
    private readonly TextBox email = Stil.Breit(new TextBox { MaxLength = 254 });
    private readonly Label fehler = new() { AutoSize = true, ForeColor = Stil.Fehler, Margin = new Padding(0, 10, 0, 0), Visible = false };

    public Termin Termin { get; }

    public TerminForm(Termin termin)
    {
        Termin = termin;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = termin.Id == 0 ? "Neuer Termin" : "Termin bearbeiten";
        BackColor = Color.White;
        ClientSize = new Size(440, 470);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;

        kategorie.Items.AddRange([.. Enum.GetValues<Kategorie>().Cast<object>()]);
        kategorie.SelectedIndexChanged += (_, _) => FelderAnpassen();

        var zeit = new TableLayoutPanel { ColumnCount = 2, RowCount = 2, AutoSize = true, Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = Padding.Empty };
        zeit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        zeit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        datum.Margin = new Padding(0, 0, 12, 0);
        zeit.Controls.Add(Stil.Beschriftung("Datum"), 0, 0);
        zeit.Controls.Add(Stil.Beschriftung("Uhrzeit"), 1, 0);
        zeit.Controls.Add(datum, 0, 1);
        zeit.Controls.Add(uhrzeit, 1, 1);

        var speichern = Stil.Knopf("Speichern", wichtig: true);
        speichern.Click += (_, _) => Speichern();
        var abbrechen = Stil.Knopf("Abbrechen");
        abbrechen.DialogResult = DialogResult.Cancel;
        AcceptButton = speichern;
        CancelButton = abbrechen;
        var knoepfe = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 18, 0, 0) };
        knoepfe.Controls.AddRange([speichern, abbrechen]);

        var formular = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 12, 24, 16) };
        formular.Controls.Add(Stil.Spalte(
            Stil.Beschriftung("Kategorie"), kategorie,
            kontaktText, kontakt,
            zusatzText, zusatz,
            zeit,
            Stil.Beschriftung("Adresse"), adresse,
            Stil.Beschriftung("E-Mail (für Absagen)"), email,
            fehler, knoepfe));
        Controls.Add(formular);

        kategorie.SelectedItem = termin.Kategorie;
        kontakt.Text = termin.Kontakt;
        zusatz.Text = termin.Zusatz;
        datum.Value = uhrzeit.Value = termin.Beginn;
        adresse.Text = termin.Adresse;
        email.Text = termin.Email;
        ActiveControl = kontakt;
        ResumeLayout(true);
    }

    private Kategorie Auswahl => (Kategorie)kategorie.SelectedItem!;

    private void FelderAnpassen()
    {
        kontaktText.Text = Auswahl.KontaktName();
        zusatzText.Text = Auswahl.ZusatzName() ?? "";
        zusatzText.Visible = zusatz.Visible = Auswahl.ZusatzName() != null;
    }

    private void Speichern()
    {
        var meldung = string.IsNullOrWhiteSpace(kontakt.Text) ? $"Bitte das Feld „{Auswahl.KontaktName()}“ ausfüllen."
            : email.Text.Trim() is { Length: > 0 } adr && !Absage.IstGueltig(adr) ? "Die E-Mail-Adresse ist ungültig."
            : null;
        if (meldung != null)
        {
            fehler.Text = meldung;
            fehler.Visible = true;
            return;
        }

        Termin.Kategorie = Auswahl;
        Termin.Kontakt = kontakt.Text.Trim();
        Termin.Zusatz = Auswahl.ZusatzName() == null ? "" : zusatz.Text.Trim();
        Termin.Beginn = datum.Value.Date + new TimeSpan(uhrzeit.Value.Hour, uhrzeit.Value.Minute, 0);
        Termin.Adresse = adresse.Text.Trim();
        Termin.Email = email.Text.Trim();
        DialogResult = DialogResult.OK;
    }
}
