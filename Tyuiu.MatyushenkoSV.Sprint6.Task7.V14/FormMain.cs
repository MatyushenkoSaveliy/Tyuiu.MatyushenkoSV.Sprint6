using Tyuiu.MatyushenkoSV.Sprint6.Task7.V14.Lib;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task7.V14;

public partial class FormMain : Form 
{
    private readonly DataService dataService = new();
    private int[,]? result;

    public FormMain()
    {
        InitializeComponent();
    }

    private void OpenClick(object? sender, EventArgs e)
    {
        using var openFileDialog = new OpenFileDialog
        {
            FileName = "InPutDataFileTask7V14.csv",
            Filter = "Файлы CSV (*.csv)|*.csv"
        };

        if (openFileDialog.ShowDialog(this) != DialogResult.OK)
            return;

        int[,] source;
        try
        {
            source = dataService.ReadMatrix(openFileDialog.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException)
        {
            MessageBox.Show(this, ex.Message, "Ошибка чтения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        result = dataService.ReplaceEvenElements(source);
        ShowMatrix(dataGridViewIn, source);
        ShowMatrix(dataGridViewOut, result);
        buttonSave.Enabled = true;
    }

    private void SaveClick(object? sender, EventArgs e)
    {
        if (result is null)
            return;

        using var saveFileDialog = new SaveFileDialog
        {
            FileName = "OutPutFileTask7.csv",
            DefaultExt = "csv",
            Filter = "Файлы CSV (*.csv)|*.csv"
        };

        if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            dataService.SaveMatrix(saveFileDialog.FileName, result);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void ShowMatrix(DataGridView grid, int[,] matrix)
    {
        grid.Rows.Clear();
        grid.ColumnCount = matrix.GetLength(1);
        grid.RowCount = matrix.GetLength(0);
        for (int row = 0; row < grid.RowCount; row++)
        {
            for (int column = 0; column < grid.ColumnCount; column++)
                grid[column, row].Value = matrix[row, column];
        }

        grid.ClearSelection();
    }

    private void HelpClick(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Таск 7 выполнил Матюшенко Савелий Владимирович, группа ИИПб-26-1.",
            "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
