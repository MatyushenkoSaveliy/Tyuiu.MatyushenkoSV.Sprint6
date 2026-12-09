using Tyuiu.MatyushenkoSV.Sprint6.Task5.V23.Lib;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task5.V23.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]   
    public void LoadFromDataFileReturnsRoundedNegativeNumbersInFileOrder()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "4\r\n-2,34567\r\n0\r\n-7; -0.12349\r\n");
            double[] expected = { -2.346, -7, -0.123 };
            CollectionAssert.AreEqual(expected, new DataService().LoadFromDataFile(path));
        }
        finally
        {
            File.Delete(path);   
        }
    }
}
