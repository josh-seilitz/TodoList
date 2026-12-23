namespace TodoList.Utils;

public class Concert
{
    public int ConcertId;
    public DateTime Date { get; set; }
    public string? Comments { get; set; }
    public required string Band { get; set; }
    public required string Adress { get; set; }
    public required string City { get; set; }
    public int Price { get; set; }
    public bool Hotel { get; set; }
    public bool TimeOffWork { get; set; }
    
    public void AddConcert(Concert concertObj)
    {
        
    }

    public void EditConcert(Concert concertObj)
    {
        
    }

    public void CheckConcert(Concert concertObj)
    {
        
    }
}