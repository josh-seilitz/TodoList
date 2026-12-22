namespace TodoList.Utils;

public class Note
{
    public int NotesId { get; set; }
    public int LinkedConcertId { get; set; }
    public required string Title { get; set; }
    public NoteCategory Category { get; set; }
    public string? Notes { get; set; }
    public DateTime Deadline { get; set; }
    public NotePriority Priority { get; set; }
    public bool IsDone { get; set; }
    
    
    
    public void AddToList()
    {
        // adds an item to the to-do list 
        string fileName = "hi";
        Database.Database database = new Database.Database();
        database.WriteToFile(fileName);
    }
}