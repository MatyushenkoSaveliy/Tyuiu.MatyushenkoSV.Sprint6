using Tyuiu.MatyushenkoSV.Sprint6.Task4.V4.Lib;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task4.V4;

public partial class FormMain : Form
{
    private const int StartValue = -5;
    private const int StopValue = 5;
    private const string OutputFileName = "OutPutFileTask4V4.txt";
    private readonly DataService dataService = new();
    private double[] values = Array.Empty<double>();

    public FormMain()
    {
        InitializeComponent();
    }

    private void CalculateClick(object? sender, EventArgs e)
    {
        values = dataService.GetMassFunction(StartValue, StopValue);
        var lines = new string[values.Length + 1];
        lines[0] = $"{"X",4}  {"F(x)",10}";
        for (int i = 0; i < values.Length; i++)
            lines[i + 1] = $"{StartValue + i,4}  {values[i],10:F2}";

        textBoxResult_MSV.Lines = lines;
        buttonSave_MSV.Enabled = true;
        panelGraph_MSV.Invalidate();
    }

    private void SaveClick(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            FileName = OutputFileName,
            Filter = "Текстовые файлы (*.txt)|*.txt",
            DefaultExt = "txt",
            RestoreDirectory = true,
            Title = "Сохранить таблицу значений"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            File.WriteAllLines(dialog.FileName, textBoxResult_MSV.Lines);
            MessageBox.Show(this, $"Файл сохранён.\n{dialog.FileName}", "Сохранение");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HelpClick(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Таск 4 выполнил Матюшенко Савелий Владимирович, группа ИИПб-26-1.",
            "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void GraphPaint(object? sender, PaintEventArgs e)
    {
        var graphics = e.Graphics;
        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        int left = 44;
        int top = 18;
        int width = panelGraph_MSV.ClientSize.Width - left - 22;
        int height = panelGraph_MSV.ClientSize.Height - top - 30;
        if (width <= 0 || height <= 0)
            return;

        double minimum = values.Length == 0 ? -1 : Math.Min(0, Math.Floor(values.Min()));
        double maximum = values.Length == 0 ? 1 : Math.Max(0, Math.Ceiling(values.Max()));
        float PlotX(double x) => left + (float)((x - StartValue) * width / (StopValue - StartValue));
        float PlotY(double y) => top + (float)((maximum - y) * height / (maximum - minimum));

        for (int x = StartValue; x <= StopValue; x++)
        {
            float position = PlotX(x);
            graphics.DrawLine(Pens.Gainsboro, position, top, position, top + height);
            graphics.DrawString(x.ToString(), Font, Brushes.DimGray, position - 8, top + height + 4);
        }

        for (int i = 0; i <= 4; i++)
        {
            double y = minimum + (maximum - minimum) * i / 4;
            float position = PlotY(y);
            graphics.DrawLine(Pens.Gainsboro, left, position, left + width, position);
            graphics.DrawString(y.ToString("0.#"), Font, Brushes.DimGray, 2, position - 8);
        }

        graphics.DrawLine(Pens.Gray, left, PlotY(0), left + width, PlotY(0));
        graphics.DrawLine(Pens.Gray, PlotX(0), top, PlotX(0), top + height);
        if (values.Length == 0)
            return;

        var points = new PointF[values.Length];
        for (int i = 0; i < values.Length; i++)
            points[i] = new PointF(PlotX(StartValue + i), PlotY(values[i]));

        using var pen = new Pen(Color.RoyalBlue, 2);
        graphics.DrawLines(pen, points);
        foreach (PointF point in points)
            graphics.FillEllipse(Brushes.RoyalBlue, point.X - 3, point.Y - 3, 6, 6);
    }
}
