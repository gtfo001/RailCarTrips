using Azure.Identity;

namespace RailCarTrips.API.Helpers
{
    public interface ITimeZoneConverter
    {
        DateTime ToUtc(DateTime localTime, string windowsTimeZoneId);
    }

    public class TimeZoneConverter : ITimeZoneConverter
    {
        public DateTime ToUtc(DateTime localTime, string windowsTimeZoneId)
        {
            try
            {
                var tz = TimeZoneInfo.FindSystemTimeZoneById(windowsTimeZoneId);
                return TimeZoneInfo.ConvertTimeToUtc(localTime, tz);
            }
            catch (TimeZoneNotFoundException ex)
            {
                // TODO: log and handle these better.
                // Just returning localTime for now, to get it working
                return localTime;

                // Fallback for non-Windows systems
                //var tz = TimeZoneInfo.FindSystemTimeZoneById((ConvertWindowsToIana(windowsTimeZoneId));)
                //return localTime.z;
                
            }
            catch(Exception ex)
            {
                // TODO: log and handle these better.
                // Just returning localTime for now, to get it working
                return localTime;
            }
        }
    }

}
