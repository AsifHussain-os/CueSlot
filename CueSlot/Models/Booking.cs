namespace CueSlot.Models;
public class Booking
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = "";
    public int? CreditsPerHour { get; set; }
    public int StartHour { get; set; }
    public int EndHour { get; set; }
}

