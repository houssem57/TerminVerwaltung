namespace TerminMeister.Forms;

// Farben und Bausteine, die alle Fenster gemeinsam nutzen
internal static class Stil
{
    public static readonly Color Dunkel = Color.FromArgb(38, 50, 72);
    public static readonly Color DunkelAktiv = Color.FromArgb(62, 78, 108);
    public static readonly Color Akzent = Color.FromArgb(14, 110, 122);
    public static readonly Color AkzentHover = Color.FromArgb(10, 88, 98);
    public static readonly Color Auswahl = Color.FromArgb(218, 238, 241);
    public static readonly Color Text = Color.FromArgb(31, 41, 59);
    public static readonly Color TextLeise = Color.FromArgb(88, 100, 120);
    public static readonly Color Linie = Color.FromArgb(220, 225, 233);
    public static readonly Color Fehler = Color.FromArgb(176, 38, 32);

    public static Font Titel => new("Segoe UI Semibold", 17f);

    public static Image Bild(string name) =>
        Image.FromStream(typeof(Stil).Assembly.GetManifestResourceStream(name)!);

    public static Button Knopf(string text, bool wichtig = false)
    {
        var knopf = new Button
        {
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(10, 4, 10, 4),
            Margin = new Padding(0, 0, 8, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = wichtig ? Akzent : Color.White,
            ForeColor = wichtig ? Color.White : Text,
            UseVisualStyleBackColor = false
        };
        knopf.FlatAppearance.BorderColor = wichtig ? Akzent : Color.FromArgb(150, 160, 176);
        knopf.FlatAppearance.MouseOverBackColor = wichtig ? AkzentHover : Color.FromArgb(240, 243, 247);
        return knopf;
    }

    public static Label Beschriftung(string text) => new()
    {
        Text = text,
        AutoSize = true,
        ForeColor = Text,
        Margin = new Padding(0, 10, 0, 3)
    };

    public static T Breit<T>(T feld) where T : Control
    {
        feld.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        feld.Margin = Padding.Empty;
        return feld;
    }

    // Eine Spalte, in der die Zeilen so hoch sind wie ihr Inhalt
    public static TableLayoutPanel Spalte(params Control[] zeilen)
    {
        var spalte = new TableLayoutPanel
        {
            ColumnCount = 1,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top
        };
        spalte.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < zeilen.Length; i++)
        {
            // Feste Zeile, sonst rutschen ausgeblendete Felder beim Einblenden an die falsche Stelle
            spalte.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            spalte.Controls.Add(zeilen[i], 0, i);
        }
        return spalte;
    }
}
