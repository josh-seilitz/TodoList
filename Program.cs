namespace TodoList;

class Program
{
    static void Main(string[] args)
    {
        int caseInput;
        Console.WriteLine("Välkommen till Highway to done!");
        string meny = "...";
        Console.WriteLine(meny);
        
        bool menyLoop = true;
        
        while (menyLoop)
        {
            if (!int.TryParse(Console.ReadLine(), out caseInput))
            {
                Console.WriteLine("Please enter a valid integer");
            }
            
            switch (caseInput)
            {
                case 1:
                    break;
                case 2:
                    menyLoop = false;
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
}