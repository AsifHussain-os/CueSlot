namespace CueSlot.Models;
public class TableBooking
{
    public int TableNumber { get; set; }
    public List<Booking> Bookings { get; set; } = new();
}
