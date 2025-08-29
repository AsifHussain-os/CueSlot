namespace CueSlot.Services;

public class BarColorService
{
    private static readonly string[] _colors =
    {
        "#9929EA", "#007F73", "#A5158C", "#B3005E",
        "#FFB84C", "#FFACAC", "#0F6292", "#FF9E9E",
        "#31E1F7","#F6F1E9"
    };

    public string GetColor(int tableNumber, int bookingId)
    {
        var seed = (tableNumber * 1000) + bookingId;
        var index = seed % _colors.Length;
        return _colors[index];
    }
}


