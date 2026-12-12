namespace Translator;

internal sealed partial class MainForm
{
    private static readonly Color Blue = Color.FromArgb(35, 73, 198);
    private static readonly Color Ink = Color.FromArgb(22, 39, 81);
    private static readonly Color Muted = Color.FromArgb(74, 90, 122);
    private static readonly Color Mist = Color.FromArgb(228, 236, 255);
    private static readonly Color Error = Color.FromArgb(160, 42, 30);
    private readonly ComboBox from = LanguageChoice("Kaynak dil", 0);
    private readonly ComboBox to = LanguageChoice("Hedef dil", 1);
    private readonly TextBox input = Editor("Kaynak metin", false);
    private readonly TextBox output = Editor("Çeviri sonucu", true);
    private readonly Button translate = ActionButton("Çevir", true);
    private readonly Button historyButton = ActionButton("Geçmiş");
    private readonly Button swap = ActionButton("Dilleri değiştir");
    private readonly Button clear = ActionButton("Temizle");
    private readonly Button copy = ActionButton("Kopyala");
    private readonly Label bytes = Caption("", 10);
    private readonly Label status = Caption("", 11);
    private readonly ProgressBar progress = new() { Dock = DockStyle.Fill, Style = ProgressBarStyle.Marquee, Visible = false, Margin = Padding.Empty };

    private static ComboBox LanguageChoice(string label, int index)
    {
        var choice = new ComboBox
        {
            AccessibleName = label, Font = new Font("Segoe UI", 12), DropDownStyle = ComboBoxStyle.DropDownList,
            Dock = DockStyle.Top, Margin = Padding.Empty, FlatStyle = FlatStyle.Flat, ForeColor = Ink
        };
        choice.Items.AddRange(Language.All);
        choice.SelectedIndex = index;
        return choice;
    }

    private static TextBox Editor(string label, bool readOnly) => new()
    {
        AccessibleName = label, Multiline = true, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 16),
        ScrollBars = ScrollBars.Vertical, BorderStyle = BorderStyle.None, ReadOnly = readOnly, ShortcutsEnabled = true,
        ForeColor = readOnly ? Ink : Color.FromArgb(25, 31, 44), BackColor = readOnly ? Mist : Color.White,
        PlaceholderText = readOnly ? "Çeviri burada görünecek" : "Bir kelime veya cümle yazın…",
        Margin = new Padding(0, 12, 0, 6)
    };

    private static Button ActionButton(string text, bool primary = false)
    {
        var b = new Button
        {
            Text = text, FlatStyle = FlatStyle.Flat, Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 2),
            BackColor = primary ? Blue : Color.FromArgb(245, 247, 253), ForeColor = primary ? Color.White : Ink,
            Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderSize = 0;
        return b;
    }

    private static Label Caption(string text, float size, bool bold = false) => new()
    {
        Text = text, ForeColor = Muted, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
        Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Margin = Padding.Empty
    };

    // Negative dimensions are proportional. Positive values reserve room for controls.
    private static TableLayoutPanel Grid(int[] widths, int[] heights)
    {
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Margin = Padding.Empty, ColumnCount = widths.Length, RowCount = heights.Length
        };
        foreach (int width in widths)
            grid.ColumnStyles.Add(new ColumnStyle(width < 0 ? SizeType.Percent : SizeType.Absolute, Math.Abs(width)));
        foreach (int height in heights)
            grid.RowStyles.Add(new RowStyle(height < 0 ? SizeType.Percent : SizeType.Absolute, Math.Abs(height)));
        return grid;
    }

    private static Control Card(string heading, ComboBox language, TextBox editor, Label note, Button action)
    {
        var card = Grid([-100], [28, 39, -100, 40]);
        card.Padding = new Padding(20, 12, 20, 16);
        card.BackColor = editor.BackColor;
        card.Controls.Add(Caption(heading, 10, true), 0, 0);
        card.Controls.Add(language, 0, 1);
        card.Controls.Add(editor, 0, 2);
        var footer = Grid([-100, 105], [-100]);
        footer.Controls.Add(note, 0, 0);
        footer.Controls.Add(action, 1, 0);
        card.Controls.Add(footer, 0, 3);
        return card;
    }

    private void BuildLayout()
    {
        Text = "Lisan • Çok Dilli Çeviri";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(241, 244, 250);
        ClientSize = new Size(965, 575);
        MinimumSize = new Size(805, 505);
        Padding = new Padding(22, 16, 22, 12);
        var root = Grid([-100], [68, 16, -100, 6, 68, 26]);
        Controls.Add(root);
        var header = Grid([72, -100, 138, 12, 146], [-100]);
        using var stream = typeof(MainForm).Assembly.GetManifestResourceStream("Translator.Assets.mark.png")!;
        using var logo = new Bitmap(stream);
        header.Controls.Add(new PictureBox
        {
            Dock = DockStyle.Fill, Image = new Bitmap(logo), SizeMode = PictureBoxSizeMode.Zoom, Margin = new Padding(0, 3, 10, 3)
        }, 0, 0);
        var brand = Grid([-100], [41, -100]);
        var name = Caption("Lisan", 23, true);
        name.ForeColor = Ink;
        brand.Controls.Add(name, 0, 0);
        brand.Controls.Add(Caption("Çok dilli sözlük ve çeviri", 10), 0, 1);
        header.Controls.Add(brand, 1, 0);
        swap.Margin = new Padding(0, 12, 0, 12);
        swap.BackColor = Color.White;
        historyButton.Margin = swap.Margin;
        historyButton.BackColor = Color.White;
        header.Controls.Add(historyButton, 2, 0);
        header.Controls.Add(swap, 4, 0);
        root.Controls.Add(header, 0, 0);
        var desks = Grid([-50, 14, -50], [-100]);
        desks.Controls.Add(Card("KAYNAK DİL", from, input, bytes, clear), 0, 0);
        desks.Controls.Add(Card("HEDEF DİL", to, output, Caption("MyMemory", 10), copy), 2, 0);
        root.Controls.Add(desks, 0, 2);
        root.Controls.Add(progress, 0, 3);
        var actions = Grid([-100, 16, 165], [-100]);
        translate.Margin = new Padding(0, 10, 0, 10);
        translate.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        actions.Controls.Add(status, 0, 0);
        actions.Controls.Add(translate, 2, 0);
        root.Controls.Add(actions, 0, 4);
        root.Controls.Add(Caption("Çevir dediğinizde metin MyMemory’ye gönderilir.     •     Ctrl + Enter ile çevirin.", 9), 0, 5);
    }
}
