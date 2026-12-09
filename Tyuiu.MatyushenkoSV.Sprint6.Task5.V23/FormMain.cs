using Tyuiu.MatyushenkoSV.Sprint6.Task5.V23.Lib;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task5.V23;

public partial class FormMain : Form
{
    private const string InputFileName = "InPutDataFileTask5V23.txt";
    private readonly DataService dataService = new();
    private double[] values = Array.Empty<double>();

    public FormMain()   
    {
        InitializeComponent();
    }

    private void OpenClick(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            FileName = InputFileName,
            Filter = "Текстовые файлы (*.txt)|*.txt",
            Title = "Открыть файл со списком чисел"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            values = dataService.LoadFromDataFile(dialog.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException)
        {
            MessageBox.Show(this, ex.Message, "Ошибка чтения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        dataGridViewResult_MSV.Rows.Clear();
        for (int i = 0; i < values.Length; i++)
            dataGridViewResult_MSV.Rows.Add(i + 1, values[i]);

        dataGridViewResult_MSV.ClearSelection();
        labelStatus_MSV.Text = $"{Path.GetFileName(dialog.FileName)} · Найдено: {values.Length}";
        panelGraph_MSV.Invalidate();
    }

    private void HelpClick(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Таск 5 выполнил Матюшенко Савелий Владимирович, группа ИИПб-26-1.",
            "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void GraphPaint(object? sender, PaintEventArgs e)
    {
        const int left = 64;
        const int top = 18;
        int width = panelGraph_MSV.ClientSize.Width - left - 18;
        int height = panelGraph_MSV.ClientSize.Height - top - 34;
        if (width <= 0 || height <= 0)
            return;

        double minimum = values.Length == 0 ? -1 : values.Min();
        double scale = minimum < 0 ? -minimum : 1;
        var graphics = e.Graphics;
        for (int i = 0; i <= 4; i++)
        {
            float y = top + height * i / 4F;
            graphics.DrawLine(i == 0 ? Pens.Gray : Pens.Gainsboro, left, y, left + width, y);
            string label = i == 0 ? "0" : (-scale * (i / 4.0)).ToString("G4");
            graphics.DrawString(label, Font, Brushes.DimGray, 4, y - 8);
        }

        if (values.Length == 0)
            return;

        float slotWidth = (float)width / values.Length;
        float barWidth = Math.Min(36F, slotWidth * 0.7F);
        int labelStep = Math.Max(1, (int)Math.Ceiling(30 / slotWidth));
        for (int i = 0; i < values.Length; i++)
        {
            float x = left + (i + 0.5F) * slotWidth;
            float barHeight = (float)(-values[i] / scale * height);
            graphics.FillRectangle(Brushes.RoyalBlue, x - barWidth / 2, top, barWidth, barHeight);
            if (i % labelStep == 0)
            {
                string number = (i + 1).ToString();
                float labelWidth = graphics.MeasureString(number, Font).Width;
                graphics.DrawString(number, Font, Brushes.DimGray, x - labelWidth / 2, top + height + 5);
            }
        }
    }
}
