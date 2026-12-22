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
    public void AddToList(Note noteObj)
    {
        // adds an item to the to-do list 
        string fileName = "Notes.json";
        Database.Database database = new Database.Database();
        string jsonString = JsonSerializer.Serialize(noteObj);
        database.WriteToFile(fileName, jsonString);
    }
}
