using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task3.V15.Lib
{
    public class DataService : ISprint6Task3V15
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            int[,] result = (int[,])matrix.Clone();

            int[] colValues = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                colValues[i] = result[i, 2];
            }

            Array.Sort(colValues);

            for (int i = 0; i < rows; i++)
            {
                result[i, 2] = colValues[i];
            }

            return result;
        }
    }
}