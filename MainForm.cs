namespace Translator;

internal sealed partial class MainForm : Form
{
    public MainForm()
    {
        Text = "Lisan • Çok Dilli Çeviri";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition = FormStartPosition.CenterScreen;
    }
}
