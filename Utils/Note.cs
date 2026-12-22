using System.Text.Json;
using TodoList.Utils.Enums;

namespace TodoList.Utils;

public class Note
{
    public int NotesId { get; set; }
    public int? LinkedConcertId { get; set; }
    public required string Title { get; set; }
    public NoteCategory Category { get; set; }
    public string? Notes { get; set; }
    public DateTime Deadline { get; set; }
    public NotePriority Priority { get; set; }
    public bool IsDone { get; set; }
    
    private readonly string _fileName = "Notes.json";

/*
    public Note(
        int notesId,
        int linkedConcertId,
        string title,
        NoteCategory category,
        string? notes,
        DateTime deadline,
        NotePriority notePriority,
        bool isDone
    )
    {
        NotesId = notesId;
        LinkedConcertId = linkedConcertId;
        Title = title;
        Category = category;
        Notes = notes;
        Deadline = deadline;
        Priority = notePriority;
        IsDone = isDone;
    }
    */

    public Note()
    {
        NotesId = GenerateIdNumber();
    }

    private int GenerateIdNumber()
    {
        int id = 0;
        int oldId = GetPastIdNumber();
        return id;
    }

    private int GetPastIdNumber()
    {
        int id = 0;

        return id;
    }

    public void AddToList(Note noteObj)
    {
        // adds an item to the to-do list 
        Database.Database database = new Database.Database();
        string jsonString = JsonSerializer.Serialize(noteObj);
        database.WriteToFile(_fileName, jsonString);
    }

    public void ReadFromList()
    {
        Database.Database database = new Database.Database();
        string jsonString = database.ReadFromFile(_fileName);
        Note note = JsonSerializer.Deserialize<Note>(jsonString)!;
        Console.WriteLine(note.NotesId);
    }

    public void EditEntry(int id)
    {
        
    }
}
