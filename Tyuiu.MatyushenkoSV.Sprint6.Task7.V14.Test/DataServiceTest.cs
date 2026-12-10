using Tyuiu.MatyushenkoSV.Sprint6.Task7.V14.Lib;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task7.V14.Test;

[TestClass]
public class DataServiceTest
{ 
    [TestMethod]
    public void ReplacesOnlyEvenValuesInSecondRow()
    {
        int[,] source = { { 2, 4, 6 }, { -2, 3, 0 }, { 8, 10, 12 } };
        int[,] expected = { { 2, 4, 6 }, { 44, 3, 44 }, { 8, 10, 12 } };
        CollectionAssert.AreEqual(expected, new DataService().ReplaceEvenElements(source));
        Assert.AreEqual(-2, source[1, 0]);
    }
}
