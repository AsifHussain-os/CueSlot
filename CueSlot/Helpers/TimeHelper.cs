
namespace CueSlot.Helpers;
public static class TimeHelper
{
    public static string GetLocalDeviceTime()
    {
        DateTime utcNow = DateTime.UtcNow;
        TimeZoneInfo localZone = TimeZoneInfo.Local;

        DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcNow, localZone);
        return localTime.ToString("dddd dd MMMM yyyy HH:mm");
    }
}