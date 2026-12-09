using Tyuiu.MatyushenkoSV.Sprint6.Task4.V4.Lib;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task4.V4.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void ValidGetMassFunction()
    {
        double[] expected = { -2.15, -2.57, -3.00, -3.83, -11.70, 3.00, 2.19, 3.31, 2.97, 1.18, 0.03 };
        CollectionAssert.AreEqual(expected, new DataService().GetMassFunction(-5, 5));
    }
}
