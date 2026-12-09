using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task4.V4.Lib;

public class DataService : ISprint6Task4V4
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
        if (startValue > stopValue)
            throw new ArgumentOutOfRangeException(nameof(stopValue));

        var values = new double[checked(stopValue - startValue + 1)];
        for (int i = 0; i < values.Length; i++)
        {
            double x = startValue + i;
            double denominator = Math.Cos(x) + x;
            values[i] = denominator == 0 ? 0 : Math.Round((2 * x + 6) / denominator - 3, 2);
        }

        return values;
    }
}
