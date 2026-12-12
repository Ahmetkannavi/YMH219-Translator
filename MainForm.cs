using System.Text;
using System.Runtime.InteropServices;

namespace Translator;

internal sealed partial class MainForm : Form
{
    private readonly TranslationService service;
    private readonly List<HistoryItem> history = [];
    private CancellationTokenSource? pending;
    private Language Source => (Language)from.SelectedItem!;
    private Language Target => (Language)to.SelectedItem!;

    public MainForm(TranslationService service)
    {
        this.service = service;
        BuildLayout();
        translate.Click += async (_, _) => await TranslateOrCancel();
        historyButton.Click += (_, _) => OpenHistory();
        swap.Click += (_, _) => Swap();
        clear.Click += (_, _) => { input.Clear(); input.Focus(); };
        copy.Click += (_, _) => CopyResult();
        input.TextChanged += (_, _) => ResetResult();
        from.SelectedIndexChanged += (_, _) => ChangeLanguages();
        to.SelectedIndexChanged += (_, _) => ChangeLanguages();
        FormClosing += (_, _) => pending?.Cancel();
        ResetResult();
    }

    private void ShowStatus(string message, bool error = false)
    {
        status.ForeColor = error ? Error : Muted;
        status.Text = message;
    }

    private void ResetResult()
    {
        output.Clear();
        copy.Enabled = false;
        int length = Encoding.UTF8.GetByteCount(input.Text);
        bytes.Text = $"{length} / {TranslationService.ByteLimit} bayt";
        bool tooLong = length > TranslationService.ByteLimit;
        bytes.ForeColor = tooLong ? Error : Muted;
        ShowStatus(tooLong ? "Metni 500 UTF-8 baytına kadar kısaltın." : "Çeviri için hazır.", tooLong);
    }

    private void ChangeLanguages()
    {
        input.RightToLeft = Source.IsRightToLeft ? RightToLeft.Yes : RightToLeft.No;
        output.RightToLeft = Target.IsRightToLeft ? RightToLeft.Yes : RightToLeft.No;
        ResetResult();
    }

    private void Swap()
    {
        string next = output.TextLength > 0 ? output.Text : input.Text;
        (from.SelectedIndex, to.SelectedIndex) = (to.SelectedIndex, from.SelectedIndex);
        input.Text = next;
        input.Focus();
    }

    private void OpenHistory()
    {
        using var dialog = new HistoryForm(history);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Selected is not { } item) return;
        from.SelectedItem = item.From;
        to.SelectedItem = item.To;
        input.Text = item.Original;
        output.Text = item.Result;
        copy.Enabled = true;
        ShowStatus("Çeviri oturum geçmişinden açıldı.");
    }

    private void CopyResult()
    {
        try { Clipboard.SetText(output.Text); ShowStatus("Çeviri panoya kopyalandı."); }
        catch (ExternalException) { ShowStatus("Panoya erişilemedi. Yeniden deneyin.", true); }
    }

    private void SetBusy(bool busy)
    {
        progress.Visible = busy;
        input.ReadOnly = busy;
        historyButton.Enabled = from.Enabled = to.Enabled = clear.Enabled = swap.Enabled = !busy;
        translate.Text = busy ? "İptal" : "Çevir";
    }

    private async Task TranslateOrCancel()
    {
        if (pending != null) { pending.Cancel(); return; }
        using var request = new CancellationTokenSource();
        pending = request;
        ResetResult();
        SetBusy(true);
        ShowStatus("MyMemory’den yanıt bekleniyor…");
        try
        {
            string result = await service.TranslateAsync(input.Text, Source, Target, request.Token);
            request.Token.ThrowIfCancellationRequested();
            history.Insert(0, new HistoryItem(Source, Target, input.Text, result, DateTime.Now));
            if (history.Count > 50) history.RemoveAt(history.Count - 1);
            output.Text = result;
            copy.Enabled = true;
            ShowStatus($"Çeviri tamamlandı.   {Source} → {Target}");
        }
        catch (TranslationException ex) { ShowStatus(ex.Message, true); }
        catch (OperationCanceledException) { if (!IsDisposed) ShowStatus("İstek iptal edildi."); }
        finally
        {
            pending = null;
            if (!IsDisposed) SetBusy(false);
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData != (Keys.Control | Keys.Enter)) return base.ProcessCmdKey(ref msg, keyData);
        if (pending == null) _ = TranslateOrCancel();
        return true;
    }
}
