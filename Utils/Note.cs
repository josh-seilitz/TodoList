using System.Text.Json;
using TodoList.Utils.Enums;

namespace TodoList.Utils;

public class Note
{
    public int NotesId { get; set; }
    public int? LinkedConcertId { get; set; }
    public string Title { get; set; }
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
        List<Note> listOfObj = new List<Note>();
        listOfObj.Add(noteObj);
        Database.Database database = new Database.Database();
        database.WriteToFile(_fileName, listOfObj);
    }

    public void ReadFromList()
    {
        Database.Database database = new Database.Database();
        List<Note> noteList = database.ReadFromFile<Note>(_fileName);
        Console.WriteLine(noteList);
    }

    public void EditEntry(int id)
    {

    }

    public void AddNote(Note noteObj)
    {
        
    }
    
    public void EditNote(Note noteObj)
    {
        
    }

    public void CheckNote(Note noteObj)
    {
        
    }

}
