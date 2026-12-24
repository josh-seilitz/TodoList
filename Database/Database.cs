using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace TodoList.Database;

public class Database
{
    private readonly string _dbPath;
    private readonly JsonSerializerOptions _jsonSerializerOptions;

    public Database()
    {
        CurDirectory dir = new CurDirectory();
        _dbPath = dir.GetProjectDirectory();
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions(){WriteIndented = true};
        _jsonSerializerOptions = jsonOptions;
    }
    
    public void WriteToFile<T>(string fileName, List<T> listOfObj)
    { // WriteToFile<>() tar den existerande datan, gör om det till en lista, lägger till den nya datan, sen skriver den
      // nya datan till JSON filen.
      // Det finns säkert bättre sätt att göra det här xD
        List<T> existingData = ReadFromFile<T>(fileName);
        existingData.AddRange(listOfObj);
        string jsonString = JsonSerializer.Serialize(existingData, _jsonSerializerOptions);
        string fullPath = Path.Combine(_dbPath, fileName);
        File.WriteAllText(fullPath, jsonString);
    }

    public void EditEntryInFile(string fileName, int id)
    {
        string fullPath = $"{_dbPath}/{fileName}";
    }
    
    public void DeleteEntry(string fileName, int id)
    {
        string fullPath = $"{_dbPath}/{fileName}";

    }

    public List<T> ReadFromFile<T>(string fileName)
   { // Denna metod läser den existerande datan, gör om det till en lista, och ger den till WriteToFile<>()
       string fullPath = Path.Combine(_dbPath, fileName);
       if (!File.Exists(fullPath))
       {
           List<T> earlyList = new List<T>();
           return earlyList;
       }
       if (new FileInfo(fullPath).Length == 0)
       {
           File.Delete(fullPath);
           List<T> earlyList = new List<T>();
           return earlyList;
       }
       string text = File.ReadAllText(fullPath);
       return JsonSerializer.Deserialize<List<T>>(text);
   }
}
