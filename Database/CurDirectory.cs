namespace TodoList.Database;

public class CurDirectory
{
    public string GetProjectDirectory()
    {
        DirectoryInfo directory = new DirectoryInfo("t");
        directory = directory.Parent.Parent.Parent.Parent;
        string curPath = directory.FullName;

        string dbPath = "Database";
        string combinedPath = Path.Combine(curPath, dbPath);
        Console.WriteLine(combinedPath);
        return combinedPath;
    }
}
