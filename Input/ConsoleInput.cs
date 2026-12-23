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
                    Console.Clear();
                    Console.WriteLine("Vad ska denna uppgift heta?");
                    Console.ReadLine();
                    
                    Console.Clear();
                    Console.WriteLine("Vilken kategori tillhör uppgiften?");
                    Console.ReadLine();
                    
                    Console.Clear();
                    Console.WriteLine("Har du någon anteckning du vill tillägga?");
                    Console.WriteLine("Om inte, Tryck enter");
                    Console.ReadLine();
                    
                    Console.Clear();
                    Console.WriteLine("Ange en deadline för uppgiften");
                    Console.ReadLine();

                    Console.Clear();
                    Console.WriteLine("Vilken prioritet vill du ha för uppgiften?");
                    Console.ReadLine();
                    
                    noteObj.AddNote(noteObj);
                    break;
                case 2:
                    Console.Clear();
                    Console.WriteLine("Skriv namn och ID för uppgiften du vill ändra");
                    Console.ReadLine();
                    
                    noteObj.EditNote(noteObj);
                    break;
                case 3:
                    Console.Clear();
                    Console.WriteLine("Skriv namn och ID för uppgiften du vill bocka av");
                    Console.ReadLine();
                    
                    noteObj.CheckNote(noteObj);
                    break;
                case 4:
                    Console.Clear();
                    foreach (Note note in NoteList)
                    {
                        Console.WriteLine("...");
                    }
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
            "3. Bocka av ett köp \n" +
            "4. Sök och filtrera \n" +
            "5. tillbaka till huvudmenyn";
        Console.WriteLine(meny3);
        
        Concert concertObj = new Concert
        {
            ConcertId = 0,
            Date = DateTime.Parse("2027-01-01"),
            Comments = "",
            Band = "Sabaton",
            Adress = "Råsta Strandväg 1",
            City = "Solna",
            Price = 1499,
            Hotel = true,
            TimeOffWork = true
        };
        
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
                    
                    Console.Clear();
                    Console.WriteLine("Vilket band ska spela?");
                    Console.ReadLine();
                    
                    Console.Clear();
                    Console.WriteLine("I vilken stad ska bandet spela?");
                    Console.ReadLine();
                    
                    Console.Clear();
                    Console.WriteLine("På vilken adress sker spelandet?");
                    Console.ReadLine();
                    
                    Console.Clear();
                    Console.WriteLine("Har du någon kommentar du vill tillägga?");
                    Console.WriteLine("Om inte, tryck enter");
                    Console.ReadLine();
                    
                    Console.Clear();
                    Console.WriteLine("Ange datumet för spelningen");
                    Console.ReadLine();

                    Console.Clear();
                    Console.WriteLine("Vilken prioritet vill du ha för uppgiften?");
                    Console.ReadLine();
                    
                    Console.Clear();
                    Console.WriteLine("Vad är priset för denna bokning?");

                    if (!int.TryParse(Console.ReadLine(), out pris))
                    {
                        Console.WriteLine("Skriv priset med siffror t.ex 200");
                    }
                    
                    Console.Clear();
                    Console.WriteLine("Har du löst boende? \n" +
                                      "Skriv Ja eller Nej");
                    Console.ReadLine();
                    
                    Console.Clear();
                    Console.WriteLine("Har du tagit ledigt från jobbet? \n" +
                                      "Skriv Ja eller Nej");
                    Console.ReadLine();
                    
                    concertObj.AddConcert(concertObj);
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
                    concertObj.EditConcert(concertObj);
                    break;
                case 3:
                    concertObj.CheckConcert(concertObj);
                    break;
                case 4:
                    foreach (Concert concert in ConcertList)
                    {
                        Console.WriteLine("...");
                    }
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