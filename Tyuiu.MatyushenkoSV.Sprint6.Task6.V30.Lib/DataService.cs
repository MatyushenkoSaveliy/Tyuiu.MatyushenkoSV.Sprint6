using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task6.V30.Lib;

public class DataService : ISprint6Task6V30 
{
    public string CollectTextFromFile(string path)
    { 
        return CollectFourthWords(File.ReadAllText(path));  
    }

    public string CollectFourthWords(string text)
    {
        using var reader = new StringReader(text);
        var words = new List<string>();
        while (reader.ReadLine() is { } line)
        {
            string[] parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 4)
                words.Add(parts[3]);
        }

        return string.Join(" ", words);
    }
}
