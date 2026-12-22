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

            /* meny val:
             =anteckningar=
             Lägg till
             Ta bort
             ändra
             Visa
             tillbaka

             =Consert=
             Lägg till
             Ta bort
             ändra
             Visa
             tillbaka

             avsluta
             */
        }
    }
    
    public static void AnteckningarMeny()
    {
        Console.Clear();
        int caseInput2;
        string meny2 =
            "1. Lägg till nya anteckningar \n" +
            "2. Ta bort anteckningar \n" +
            "3. Ändra anteckningar \n" +
            "4. Visa existerande anteckningar \n" +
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

    public static void KonsertMeny()
    {
        Console.Clear();
        int caseInput3;
        string meny3 =
            "1. Lägg till en konsert \n" +
            "2. Ta bort en konsert \n" +
            "3. Ändra en konsert \n" +
            "4. Visa kommande konserter \n" +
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