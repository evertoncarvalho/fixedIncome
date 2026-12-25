namespace FixedIncomeManager.Models;

public class Holiday
{
    public ulong Id { get; set; }
    public DateTime Date { get; set; }
    public Holiday(DateTime date)
    {
        Date = date;
    }
}
