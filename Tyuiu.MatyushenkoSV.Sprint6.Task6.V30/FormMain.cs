using Tyuiu.MatyushenkoSV.Sprint6.Task6.V30.Lib;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task6.V30;

public partial class FormMain : Form
{
    private readonly DataService dataService = new();

    public FormMain()
    {
        InitializeComponent();   
    }

    private void OpenClick(object? sender, EventArgs e)  
    {
        using var openFileDialog = new OpenFileDialog
        {
            FileName = "InPutDataFileTask6V30.txt",
            Filter = "Текстовые файлы (*.txt)|*.txt",
            Title = "Открыть исходный текст"
        };

        if (openFileDialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            string text = File.ReadAllText(openFileDialog.FileName);
            textBoxIn.Text = text;
            textBoxOut.Text = dataService.CollectFourthWords(text);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "Ошибка чтения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HelpClick(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Таск 6 выполнил Матюшенко Савелий Владимирович, группа ИИПб-26-1.",
            "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
