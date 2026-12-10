using Tyuiu.MatyushenkoSV.Sprint6.Task6.V30.Lib;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task6.V30.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void CollectTextFromFileTakesFourthWordFromEachLine()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "один  два\tтри четыре пять\r\n\r\nкороткая строка\nа б в г д");
            Assert.AreEqual("четыре г", new DataService().CollectTextFromFile(path));
        }
        finally
        {
            File.Delete(path); 
        }
    }
}
