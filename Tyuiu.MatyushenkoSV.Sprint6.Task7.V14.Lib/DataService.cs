using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task7.V14.Lib;

public class DataService : ISprint6Task7V14
{
    public int[,] GetMatrix(string path)
    {
        return ReplaceEvenElements(ReadMatrix(path));
    }
      
    public int[,] ReadMatrix(string path)
    {
        string[] lines = File.ReadAllLines(path);
        if (lines.Length < 2)
            throw new FormatException("В матрице должно быть не меньше двух строк.");

        int columns = lines[0].Split(';').Length;
        var matrix = new int[lines.Length, columns];
        for (int row = 0; row < lines.Length; row++)
        {
            string[] cells = lines[row].Split(';');
            if (cells.Length != columns)
                throw new FormatException($"Строка {row + 1}: ожидалось {columns} столбцов.");

            for (int column = 0; column < columns; column++)
            {
                if (!int.TryParse(cells[column], NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                    throw new FormatException($"Строка {row + 1}, столбец {column + 1}: ожидается целое число.");

                matrix[row, column] = value;
            }
        }

        return matrix;
    }

    public int[,] ReplaceEvenElements(int[,] source)
    {
        var result = (int[,])source.Clone();
        for (int column = 0; column < result.GetLength(1); column++)
        {
            if (result[1, column] % 2 == 0)
                result[1, column] = 44;
        }

        return result;
    }

    public void SaveMatrix(string path, int[,] matrix)
    {
        using var writer = new StreamWriter(path);
        var cells = new string[matrix.GetLength(1)];
        for (int row = 0; row < matrix.GetLength(0); row++)
        {
            for (int column = 0; column < cells.Length; column++)
                cells[column] = matrix[row, column].ToString(CultureInfo.InvariantCulture);

            writer.WriteLine(string.Join(";", cells));
        }
    }
}
