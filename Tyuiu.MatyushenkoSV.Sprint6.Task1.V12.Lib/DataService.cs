using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task1.V12.Lib
{
    public class DataService : ISprint6Task1V12
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];

            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                if (2 - x == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    double y = Math.Sin(x) + (Math.Cos(x) + 1) / (2 - x) + 2 * x;
                    valueArray[count] = Math.Round(y, 2);
                }
                count++;
            }

            return valueArray;
        }
    }
}