namespace CueSlot.Services;

using CueSlot.Models;
using System.Reflection;
using System.Text.Json;

public class BookingService
{
    public async Task<List<TableBooking>> GetBookingsAsync()
    {
        try
        {
            // Get the assembly
            var assembly = Assembly.GetExecutingAssembly();

            // Full resource name = default namespace + folder + filename
            var resourceName = "CueSlot.JsonData.TableBooking.json";

            // Read embedded JSON
            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream == null)
                return new List<TableBooking>();

            using var reader = new StreamReader(stream);
            var json = await reader.ReadToEndAsync();

            // Deserialize
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var data = JsonSerializer.Deserialize<BookingData>(json, options);

            return data?.TableBookings ?? new List<TableBooking>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading JSON: {ex.Message}");
            return new List<TableBooking>();
        }
    }

    public int CalculateTotalBookings(List<TableBooking> tables) =>
        tables.Sum(t => t.Bookings.Count);

    public int CalculateTotalHours(List<TableBooking> tables) =>
        tables.Sum(t => t.Bookings.Sum(b => b.EndHour - b.StartHour));
}
