using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task5.V23.Lib;

public class DataService : ISprint6Task5V23
{
    public double[] LoadFromDataFile(string path)
    {
        var result = new List<double>();  
        int lineNumber = 0;
        foreach (string line in File.ReadLines(path))
        {
            lineNumber++;
            string[] tokens = line.Split(new[] { ' ', '\t', ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string token in tokens)
            {
                if (!double.TryParse(token.Replace(',', '.'), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double value) || !double.IsFinite(value))
                {
                    throw new FormatException($"Строка {lineNumber}: «{token}» не является числом.");
                }

                if (value < 0)
                    result.Add(Math.Round(value, 3));
            }
        }

        return result.ToArray();
    }
}
