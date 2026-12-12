using System.Text;

namespace Translator;

internal sealed record HistoryItem(Language From, Language To, string Original, string Result, DateTime Time);

internal sealed class HistoryForm : Form
{
    private readonly ListView rows = new()
    {
        Dock = DockStyle.Fill, View = View.Details, MultiSelect = false, FullRowSelect = true,
        HideSelection = false, BorderStyle = BorderStyle.None, AccessibleName = "Çeviriler"
    };
    private readonly List<HistoryItem> items;
    public HistoryItem? Selected => rows.SelectedItems.Count == 1 ? (HistoryItem?)rows.SelectedItems[0].Tag : null;

    public HistoryForm(List<HistoryItem> items)
    {
        this.items = items;
        Text = "Oturum geçmişi";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        ClientSize = new Size(780, 365);
        MinimumSize = new Size(620, 310);
        Padding = new Padding(18);
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(241, 244, 250);
        StartPosition = FormStartPosition.CenterParent;
        rows.Columns.Add("Saat", 74);
        rows.Columns.Add("Dil çifti", 95);
        rows.Columns.Add("Kaynak", 270);
        rows.Columns.Add("Çeviri", 280);
        foreach (var item in items)
        {
            string[] fields = [item.Time.ToString("HH:mm"), $"{item.From.Code} → {item.To.Code}",
                item.Original.ReplaceLineEndings(" "), item.Result.ReplaceLineEndings(" ")];
            rows.Items.Add(new ListViewItem(fields) { Tag = item });
        }
        var info = new Label { Dock = DockStyle.Top, Height = 40, Text = "Son 50 çeviri bu oturumda tutulur. Pencereyi kapatınca ana ekrana dönersiniz." };
        var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, Padding = new Padding(0, 6, 0, 0) };
        var open = new Button { Text = "Seçileni aç", Size = new Size(130, 34), Enabled = false };
        var save = new Button { Text = "TXT kaydet…", Size = open.Size, Enabled = items.Count > 0 };
        var clear = new Button { Text = "Geçmişi sil", Size = open.Size, Enabled = save.Enabled };
        rows.SelectedIndexChanged += (_, _) => open.Enabled = Selected != null;
        rows.DoubleClick += (_, _) => open.PerformClick();
        open.Click += (_, _) => DialogResult = DialogResult.OK;
        save.Click += (_, _) => SaveHistory();
        clear.Click += (_, _) =>
        {
            if (MessageBox.Show(this, "Bu oturumdaki çeviriler geçmişten silinsin mi?", "Geçmişi sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            rows.Items.Clear();
            items.Clear();
            save.Enabled = clear.Enabled = false;
            info.Text = "Geçmiş temizlendi.";
        };
        if (items.Count == 0) info.Text = "Bu oturumda henüz çeviri yapılmadı.";
        bar.Controls.AddRange([open, save, clear]);
        Controls.AddRange([rows, bar, info]);
    }

    private void SaveHistory()
    {
        using var dialog = new SaveFileDialog { FileName = "ceviriler.txt", Filter = "Metin dosyası (*.txt)|*.txt" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var lines = items.SelectMany(i => new[] { $"{i.Time:dd.MM.yyyy HH:mm}   {i.From} → {i.To}", i.Original, i.Result, "" });
            File.WriteAllLines(dialog.FileName, lines, new UTF8Encoding(true));
            MessageBox.Show(this, "Çeviri geçmişi kaydedildi.", Text);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Dosya yazılamadı. Yazılabilir bir konum seçin.\n" + ex.Message, Text);
        }
    }
}
