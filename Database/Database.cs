using System.Text.Json;

namespace TodoList.Database;

public class Database
{
    public string ConcertFile = "Concert.json";
    public string NoteFile = "Notes.json";
    private readonly string _dbPath = $"{AppContext.BaseDirectory}/Database";
    
    public void WriteToFile(string fileName, string jsonString)
    {
        // skriver till vår databas fil och kan användas från överallt.
        string fullPath = $"{_dbPath}/{fileName}";
        File.WriteAllText(fullPath, jsonString);

        Console.WriteLine(File.ReadAllText(fullPath));
    }

    public void EditEntryInFile(string fileName, int id)
    {
        
    }

    public void ReadFromFile(string fileName)
    {
        // läser från filen vid behov
    }

    public void DeleteEntry(string fileName, int id)
    {
        
    }
}
