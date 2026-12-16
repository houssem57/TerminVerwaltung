using System.Diagnostics;
using TerminMeister.Daten;

namespace TerminMeister.Forms;

// Hauptfenster: links die Kategorien, rechts die Termine
public class HauptForm : Form
{
    private readonly TerminSpeicher speicher;
    private readonly Benutzer benutzer;
    private Kategorie? filter;

    private readonly List<(Button Knopf, Kategorie? Kategorie)> seiten = [];
    private readonly Label titel = new() { AutoSize = true, Font = Stil.Titel, ForeColor = Stil.Text, Margin = Padding.Empty };
    private readonly Label naechster = new() { AutoSize = true, ForeColor = Stil.TextLeise, Margin = new Padding(2, 2, 0, 14) };
    private readonly CheckBox vergangene = new() { Text = "Vergangene anzeigen", AutoSize = true, ForeColor = Stil.TextLeise, Margin = new Padding(8, 6, 0, 0) };
    private readonly Label leer = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Stil.TextLeise };
    private readonly DataGridView liste = new();
    private readonly Button neu = Stil.Knopf("Neuer Termin", wichtig: true);
    private readonly Button bearbeiten = Stil.Knopf("Bearbeiten");
    private readonly Button absagen = Stil.Knopf("Absagen");
    private readonly Button loeschen = Stil.Knopf("Löschen");

    // true: zurück zur Anmeldung statt die App zu beenden
    public bool Abgemeldet { get; private set; }

    public HauptForm(TerminSpeicher speicher, Benutzer benutzer)
    {
        this.speicher = speicher;
        this.benutzer = benutzer;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "TerminMeister";
        BackColor = Color.White;
        ClientSize = new Size(1080, 620);
        MinimumSize = new Size(860, 480);
        StartPosition = FormStartPosition.CenterScreen;

        neu.Click += (_, _) => Neu();
        bearbeiten.Click += (_, _) => Bearbeiten();
        absagen.Click += (_, _) => Absagen();
        loeschen.Click += (_, _) => Loeschen();
        vergangene.CheckedChanged += (_, _) => Aktualisieren();

        ListeEinrichten();
        var knoepfe = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 0, 0, 14), WrapContents = false };
        knoepfe.Controls.AddRange([neu, bearbeiten, absagen, loeschen, vergangene]);

        var rahmen = new Panel { Dock = DockStyle.Fill };
        rahmen.Controls.AddRange([liste, leer]);
        var inhalt = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28, 22, 28, 24) };
        inhalt.Controls.Add(rahmen);
        inhalt.Controls.Add(Stil.Spalte(titel, naechster, knoepfe));

        Controls.Add(inhalt);
        Controls.Add(Seitenleiste());
        ResumeLayout(true);

        FilterSetzen(null);
    }

    private Panel Seitenleiste()
    {
        var leiste = new Panel { Dock = DockStyle.Left, Width = 210, BackColor = Stil.Dunkel, Padding = new Padding(12, 20, 12, 14) };

        var abmelden = SeitenKnopf("Abmelden", null);
        abmelden.Dock = DockStyle.Bottom;
        abmelden.Click += (_, _) => { Abgemeldet = true; Close(); };
        var angemeldet = new Label
        {
            Text = benutzer.Name,
            Dock = DockStyle.Bottom,
            Height = 28,
            AutoEllipsis = true,
            UseMnemonic = false,
            Padding = new Padding(8, 0, 0, 0),
            ForeColor = Color.FromArgb(176, 188, 210)
        };

        var kategorien = new List<Control>
        {
            new Label
            {
                Text = "TerminMeister",
                Font = new Font("Segoe UI Semibold", 13f),
                ForeColor = Color.White,
                AutoSize = true,
                Margin = new Padding(6, 0, 0, 18)
            }
        };
        foreach (var kategorie in (Kategorie?[])[null, .. Enum.GetValues<Kategorie>().Cast<Kategorie?>()])
        {
            var knopf = SeitenKnopf(kategorie?.ToString() ?? "Alle Termine", kategorie);
            knopf.Click += (_, _) => FilterSetzen(kategorie);
            seiten.Add((knopf, kategorie));
            kategorien.Add(knopf);
        }

        leiste.Controls.Add(Stil.Spalte([.. kategorien]));
        leiste.Controls.Add(angemeldet);
        leiste.Controls.Add(abmelden);
        return leiste;
    }

    private static Button SeitenKnopf(string text, Kategorie? kategorie)
    {
        var knopf = new Button
        {
            Text = kategorie == null ? text : "  " + text,
            Height = 44,
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            Margin = new Padding(0, 0, 0, 4),
            Padding = new Padding(6, 0, 0, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = Stil.Dunkel,
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft,
            UseVisualStyleBackColor = false
        };
        knopf.FlatAppearance.BorderSize = 0;
        knopf.FlatAppearance.MouseOverBackColor = Stil.DunkelAktiv;
        if (kategorie != null)
        {
            knopf.Image = new Bitmap(Stil.Bild(kategorie.ToString()!), knopf.LogicalToDeviceUnits(new Size(28, 28)));
            knopf.ImageAlign = ContentAlignment.MiddleLeft;
            knopf.TextImageRelation = TextImageRelation.ImageBeforeText;
        }
        return knopf;
    }

    private void ListeEinrichten()
    {
        liste.Dock = DockStyle.Fill;
        liste.AutoGenerateColumns = false;
        liste.ReadOnly = true;
        liste.MultiSelect = false;
        liste.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        liste.AllowUserToAddRows = liste.AllowUserToDeleteRows = liste.AllowUserToResizeRows = false;
        liste.RowHeadersVisible = false;
        liste.BackgroundColor = Color.White;
        liste.BorderStyle = BorderStyle.None;
        liste.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        liste.GridColor = Stil.Linie;
        liste.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        liste.RowTemplate.Height = LogicalToDeviceUnits(38);
        liste.StandardTab = true;

        liste.EnableHeadersVisualStyles = false;
        liste.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        liste.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        liste.ColumnHeadersHeight = LogicalToDeviceUnits(36);
        var kopf = liste.ColumnHeadersDefaultCellStyle;
        kopf.WrapMode = DataGridViewTriState.False;
        kopf.BackColor = kopf.SelectionBackColor = Color.White;
        kopf.ForeColor = kopf.SelectionForeColor = Stil.TextLeise;
        var zelle = liste.DefaultCellStyle;
        zelle.ForeColor = zelle.SelectionForeColor = Stil.Text;
        zelle.SelectionBackColor = Stil.Auswahl;

        Spalte("Datum", 80, t => t.Beginn.ToString("ddd, dd.MM.yyyy"));
        Spalte("Uhrzeit", 50, t => t.Beginn.ToString("HH:mm"));
        Spalte("Kategorie", 60, t => t.Kategorie.ToString());
        Spalte("Kontakt", 120, t => t.Kontakt);
        Spalte("Details", 100, t => t.Zusatz);
        Spalte("Adresse", 150, t => t.Adresse);
        Spalte("E-Mail", 130, t => t.Email);

        // Diese Spalten bleiben auch im kleinsten Fenster lesbar
        liste.Columns[0].MinimumWidth = LogicalToDeviceUnits(108);
        liste.Columns[1].MinimumWidth = LogicalToDeviceUnits(62);
        liste.Columns[2].MinimumWidth = LogicalToDeviceUnits(76);

        liste.CellFormatting += (_, e) =>
        {
            if (e.RowIndex >= 0 && liste.Rows[e.RowIndex].DataBoundItem is Termin termin)
            {
                e.Value = ((Func<Termin, string>)liste.Columns[e.ColumnIndex].Tag!)(termin);
                e.FormattingApplied = true;
                if (termin.Beginn < DateTime.Now)
                    e.CellStyle!.ForeColor = e.CellStyle.SelectionForeColor = Stil.TextLeise;
            }
        };
        liste.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Bearbeiten(); };
        liste.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) Bearbeiten();
            else if (e.KeyCode == Keys.Delete) Loeschen();
            else return;
            e.Handled = true;
        };
        // Rechtsklick wählt die Zeile aus, für die das Menü gilt
        liste.CellMouseDown += (_, e) =>
        {
            if (e is { Button: MouseButtons.Right, RowIndex: >= 0 })
                liste.CurrentCell = liste[e.ColumnIndex, e.RowIndex];
        };

        var menue = new ContextMenuStrip();
        menue.Items.Add("Bearbeiten", null, (_, _) => Bearbeiten());
        menue.Items.Add("Absagen", null, (_, _) => Absagen());
        menue.Items.Add("Löschen", null, (_, _) => Loeschen());
        menue.Opening += (_, e) => e.Cancel = Auswahl == null;
        liste.ContextMenuStrip = menue;
    }

    private void Spalte(string titel, int anteil, Func<Termin, string> wert) =>
        liste.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = titel,
            FillWeight = anteil,
            Tag = wert,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });

    private Termin? Auswahl => liste.CurrentRow?.DataBoundItem as Termin;

    public void FilterSetzen(Kategorie? kategorie)
    {
        filter = kategorie;
        titel.Text = kategorie?.ToString() ?? "Alle Termine";
        foreach (var (knopf, eigene) in seiten)
            knopf.BackColor = eigene == kategorie ? Stil.DunkelAktiv : Stil.Dunkel;
        Aktualisieren();
    }

    private void Aktualisieren(long? auswaehlen = null)
    {
        var jetzt = DateTime.Now;
        var termine = speicher.Laden(benutzer, filter, vergangene.Checked ? null : jetzt.Date);
        liste.DataSource = termine;

        var index = termine.FindIndex(t => t.Id == auswaehlen);
        if (index >= 0)
            liste.CurrentCell = liste[0, index];

        var kommend = termine.Find(t => t.Beginn >= jetzt);
        naechster.Text = kommend == null
            ? "Kein kommender Termin"
            : $"Nächster Termin: {kommend.Beginn:ddd, dd.MM.yyyy} um {kommend.Beginn:HH:mm} Uhr, {kommend.Kontakt}";
        naechster.UseMnemonic = false;

        leer.Text = "Keine Termine. Über „Neuer Termin“ können Sie einen anlegen.";
        liste.Visible = termine.Count > 0;
        leer.Visible = termine.Count == 0;
        bearbeiten.Enabled = absagen.Enabled = loeschen.Enabled = termine.Count > 0;
    }

    private void Neu()
    {
        var termin = new Termin { Kategorie = filter ?? Kategorie.Arzt, Beginn = DateTime.Today.AddDays(1).AddHours(9) };
        DialogZeigen(termin);
    }

    private void Bearbeiten()
    {
        if (Auswahl is { } termin)
            DialogZeigen(termin);
    }

    private void DialogZeigen(Termin termin)
    {
        using var dialog = new TerminForm(termin);
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        speicher.Speichern(benutzer, termin);
        Aktualisieren(termin.Id);
    }

    private void Absagen()
    {
        if (Auswahl is not { } termin)
            return;
        if (!Absage.IstGueltig(termin.Email))
        {
            MessageBox.Show(this, "Für diesen Termin ist keine E-Mail-Adresse gespeichert. Sie können sie unter „Bearbeiten“ eintragen.",
                "Absagen", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(Absage.MailLink(termin, benutzer.Name)) { UseShellExecute = true });
        }
        catch (System.ComponentModel.Win32Exception)
        {
            MessageBox.Show(this, "Auf diesem PC ist kein Mailprogramm eingerichtet.",
                "Absagen", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void Loeschen()
    {
        if (Auswahl is not { } termin)
            return;
        var antwort = MessageBox.Show(this,
            $"Termin am {termin.Beginn:dd.MM.yyyy} um {termin.Beginn:HH:mm} Uhr ({termin.Kontakt}) löschen?",
            "Termin löschen", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (antwort != DialogResult.Yes)
            return;
        speicher.Loeschen(benutzer, termin.Id);
        Aktualisieren();
    }
}
