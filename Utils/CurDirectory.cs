namespace TodoList.Utils;

public class CurDirectory
{
    public string GetProjectDirectory()
    {
        DirectoryInfo directory = new DirectoryInfo("t");
        directory = directory.Parent.Parent.Parent.Parent;
        string curPath = directory.FullName.ToString();

        string dbPath = "Database";
        string combinedPath = Path.Combine(curPath, dbPath).ToString();
        Console.WriteLine(combinedPath);
        return combinedPath;
    }
}
