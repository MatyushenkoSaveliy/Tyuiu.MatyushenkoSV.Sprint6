using Tyuiu.MatyushenkoSV.Sprint6.Task3.V15.Lib;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task3.V15
{
    public partial class FormMain : Form
    {
        private readonly DataService dataService = new();
        private readonly int[,] matrix =
        {
            { 33,  28, 31,  19,   4 },
            {  1,  32, -3, -17, -12 },
            { 24, -19, 26,  31,  -3 },
            { 30, -16, 29,  28,   8 },
            { 30,   5, 11,   7,  32 }
        };

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object? sender, EventArgs e)
        {
            ShowMatrix(dataGridViewMatrix_MSV, matrix);
        }

        private void buttonDone_MSV_Click(object? sender, EventArgs e)
        {
            ShowMatrix(dataGridViewResult_MSV, dataService.Calculate(matrix));
        }

        private void buttonHelp_MSV_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(this, "Таск 3 выполнил Матюшенко Савелий Владимирович, группа ИИПб-26-1.",
                "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void ShowMatrix(DataGridView grid, int[,] values)
        {
            grid.ColumnCount = values.GetLength(1);
            grid.RowCount = values.GetLength(0);

            for (int row = 0; row < grid.RowCount; row++)
            {
                for (int column = 0; column < grid.ColumnCount; column++)
                {
                    grid[column, row].Value = values[row, column];
                }
            }

            grid.ClearSelection();
        }
    }
}
