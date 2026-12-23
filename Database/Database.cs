using System.CodeDom.Compiler;
using System.Text.Json;
using System.Text.Json.Serialization;
using TodoList.Utils;

namespace TodoList.Database;

public class Database
{
    public string ConcertFile = "Concert.json";
    public string NoteFile = "Notes.json";
    private readonly string _dbPath;
    private readonly JsonSerializerOptions _jsonSerializerOptions;


    public Database()
    {
        CurDirectory dir = new CurDirectory();
        _dbPath = dir.GetProjectDirectory();
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions();
        jsonOptions.WriteIndented = true;
        _jsonSerializerOptions = jsonOptions;
    }
    
    public void WriteToFile<T>(string fileName, List<T> listOfObj)
    {
        List<T> existingData = ReadFromFile<T>(fileName);
        existingData.AddRange(listOfObj);
        string jsonString = JsonSerializer.Serialize(existingData, _jsonSerializerOptions);
        string fullPath = Path.Combine(_dbPath, fileName);;
        File.WriteAllText(fullPath, jsonString);
    }
    
    public List<T> ReadFromFile<T>(string fileName)
    {
        string fullPath = Path.Combine(_dbPath, fileName);;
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
        List<T> list = JsonSerializer.Deserialize<List<T>>(text);
        return list;
    }

    public void EditEntryInFile(string fileName, int id)
    {
        string fullPath = $"{_dbPath}/{fileName}";
    }
    
    public void DeleteEntry(string fileName, int id)
    {
        string fullPath = $"{_dbPath}/{fileName}";

    }

/*
     public List<T> PrepareListSerialization<T>(string fileName, List<T> listOfObj)
     {
         List<T> list; 
         
         
         return list;
    }
*/
}
