using System.Text.Json;
using TodoList.Utils;

namespace TodoList.Database;

public class Database
{
    public string ConcertFile = "Concert.json";
    public string NoteFile = "Notes.json";
    private readonly string _dbPath;

    public Database()
    {
        CurDirectory dir = new CurDirectory();
        _dbPath = dir.GetProjectDirectory();
    }
    
    public void WriteToFile(string fileName, string jsonString)
    { // vi ger noteObj och concertObj default värden av "null" för att markera dem som frivilliga
        string fullPath = $"{_dbPath}/{fileName}";
        File.AppendAllText(fullPath, jsonString);
    }

    public void EditEntryInFile(string fileName, int id)
    {
        string fullPath = $"{_dbPath}/{fileName}";
    }

    public string ReadFromFile(string fileName)
    {
        // läser från filen vid behov
        string fullPath = $"{_dbPath}/{fileName}";
        string output = File.ReadAllText(fullPath);
        return output;
    }

    public void DeleteEntry(string fileName, int id)
    {
        string fullPath = $"{_dbPath}/{fileName}";

    }

    /* // WIP
     public static List<T> PrepareListSerialization<T>(ReadOnlySpan<byte> utf8Json)
    {
        List<T> list;
        
    }
    */
}
