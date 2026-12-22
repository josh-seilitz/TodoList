namespace TodoList.Utils;

public class Note
{
    public void AddToList()
    {
        // adds an item to the to-do list 
        string fileName = "hi";
        Database.Database database = new Database.Database();
        database.WriteToFile(fileName);
    }
}