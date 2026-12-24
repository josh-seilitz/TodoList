using TodoList.Utils;
using TodoList.Utils.Enums;

namespace TodoList;

class Program
{
    
    static void Main(string[] args)
    {
        Note noteObj = new Note(1)
        {
            LinkedConcertId = 0,
            Title = "Need a train!",
            Category = NoteCategory.BookTrain,
            Notes = "",
            Deadline = DateTime.Parse("2027-01-01"),
            Priority = NotePriority.Highest,
            IsDone = true
        };
        noteObj.AddToList(noteObj);
        noteObj.ReadFromList(noteObj);

    }
    
}