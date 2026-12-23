using TodoList.Utils;
using TodoList.Utils.Enums;

namespace TodoList.Input;

public class ConsoleInput
{
    public static void HuvudMeny()
    {
        int caseInput;
        Console.WriteLine("Välkommen till Highway to done!");
        Console.Write("Använd menyn för att navigera. \n");
        string meny =
            "1. Anteckningar \n" +
            "2. Konserter \n" +
            "3. Avsluta programmet \n";
        Console.WriteLine(meny);

        bool menyLoop = true;

        while (menyLoop)
        {
            if (!int.TryParse(Console.ReadLine(), out caseInput))
            {
                Console.WriteLine("Ange ett tillåtet värde");
            }

            switch (caseInput)
            {
                case 1:
                    AnteckningarMeny();
                    break;
                case 2:
                    KonsertMeny();
                    break;
                case 3:
                    Console.Clear();
                    Console.WriteLine("Tack för att du använt Highway to done! \n");
                    Console.WriteLine("Avslutar...");
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Välj ett av valen ovan");
                    continue;
            }
        }
    }
    
    private static void AnteckningarMeny()
    {
        Console.Clear();
        int caseInput2;
        string meny2 =
            "1. Lägg till en ny uppgift \n" +
            "2. Ta bort eller ändra en uppgift \n" +
            "3. bocka av en uppgift \n" +
            "4. Sortera och filtrera uppgifter \n" +
            "5. tillbaka till huvudmenyn";
        Console.WriteLine(meny2);
        
        bool menyLoop2 = true;
            
        while (menyLoop2)
        {
            if (!int.TryParse(Console.ReadLine(), out caseInput2))
            {
                Console.WriteLine("Ange ett tillåtet värde");
            }
            
            switch (caseInput2)
            {
                case 1:
                    Concert concertObj = new Concert
                    {
                        ConcertId = 0,
                        Date = DateTime.Parse("2027-01-01"),
                        Comments = "",
                        Band = "Sabaton",
                        Adress = "Råsta Strandväg 1",
                        City = "Stockholm",
                        Price = 1499,
                        Hotel = true,
                        TimeOffWork = true
                    };
                    
                    
                    break;
                case 2:
                    break;
                case 3:
                    break;
                case 4:
                    break;
                case 5:
                    Console.Clear();
                    HuvudMeny();
                    break;
                default:
                    Console.WriteLine("Välj ett av valen ovan");
                    continue;
                    
            }
        }
    }

    private static void KonsertMeny()
    {
        Console.Clear();
        int caseInput3;
        string meny3 =
            "1. Lägg till en bokning \n" +
            "2. Ta bort eller ändra en bokning \n" +
            "3. Bocka av en bokning \n" +
            "4. Sök och filtrera bokningar \n" +
            "5. tillbaka till huvudmenyn";
        Console.WriteLine(meny3);
        
        bool menyLoop3 = true;

        while (menyLoop3)
        {
            if (!int.TryParse(Console.ReadLine(), out caseInput3))
            {
                Console.WriteLine("Ange ett tillåtet värde");
            }

            switch (caseInput3)
            {
                case 1:
                    Note noteObj = new Note
                    {
                        NotesId = 0,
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
                    break;
                case 2:
                    break;
                case 3:
                    break;
                case 4:
                    
                    break;
                case 5:
                    Console.Clear();
                    HuvudMeny();
                    break;
                default:
                    Console.WriteLine("Välj ett av valen ovan");
                    continue;
            }
        }
    }
}