using System.Globalization;

namespace TradeBooking.API.Repository.BrokerRepository.Helpers
{
    /// <summary>
    /// A centralized utility class for safely parsing dirty or unpredictable CSV string data.
    /// By extracting this logic here, we strict to the DRY (Don't Repeat Yourself) principle and keep our broker Parsers clean and focused strictly on mapping.
    /// </summary>
    public static class BrokerParsingHelpers
    {
        /// <summary>
        /// Safely converts a raw CSV string into a decimal. 
        /// Uses NumberStyles.Any to gracefully ignore currency symbols ($), commas, and trailing spaces.
        /// </summary>
        /// <param name="numberString">The raw string from the CSV.</param>
        /// <returns>The parsed decimal, or 0m if the string is empty/corrupted.</returns>
        public static decimal ParseDecimalSafe(string numberString)
        {
            /*
            *  NumberStyles.Any: 
            *  This successfully strips out invisible character BOMs, currency symbols, and formatting commas.
            *  Completely bypassing strict type-conversion exceptions and making our ingestion pipeline invincible to dirty broker data.
            */
            if (decimal.TryParse(numberString, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
            {
                return result;
            }

            return 0m;
        }

        /// <summary>
        /// Safely converts a single date string into a DateTime object.
        /// </summary>
        /// <param name="dateString">The raw date string.</param>
        /// <returns>The parsed DateTime, or UTC Now if corrupted.</returns>
        public static DateTime ParseDateTimeSafe(string dateString)
        {
            if (DateTime.TryParse(dateString, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                return date;
            }

            return DateTime.UtcNow;
        }

        /// <summary>
        /// Safely combines separated date and time strings into a single DateTime object.
        /// Specifically guards against invalid > 24-hour time entries (like 28:30:00).
        /// </summary>
        /// <param name="dateString">The date string.</param>
        /// <param name="timeString">The time string.</param>
        /// <returns></returns>
        public static DateTime ParseDateTimeSafe(string dateString, string timeString)
        {
            /* 
            *  Format:
            *  We are telling the parser exactly what format to expect. 
            *  1 or 2 digits for the month, 1 or 2 digits for the day, and 4 digits for the year
            */
            if (DateTime.TryParseExact(s: dateString, format: "M/d/yyyy", provider: CultureInfo.InvariantCulture, style: DateTimeStyles.None, result: out var date))
            {
                /*
                *  For a valid date: 
                *  We safely try to parse the time string (Example: "09:15:00") into a TimeSpan object (which represents a duration of hours/minutes/seconds)
                *  
                *  Time.Days == 0:
                *  This is the secret weapon against dirty data. In the specific Apex CSV file, there is a broken time entry of "28:30:00". 
                *  If C# parses 28 hours, it converts it to 1 Day, 4 Hours, and 30 Minutes. 
                *  By enforcing time.Days == 0, we are saying, "Only accept this time if it is a standard 24-hour clock value."
                */
                if (TimeSpan.TryParse(timeString, out var time) && time.Days == 0)
                {
                    /* It adds the time to the date */
                    return date.Add(time);
                }

                /* 
                *  Fallback Option 1: 
                *  If the time string was corrupted (e.g., "28:30:00" or "N/A"), the inner if statement fails. 
                *  Instead of crashing, the code safely falls down to this line and just returns the parsed date at exactly midnight. 
                *  We lose the time precision, but we successfully start the trade! 
                */
                return date;
            }

            /* 
            *  Fallback Option 2: 
            *  If the date string was corrupted (e.g., "N/A" or an invalid date), the outer if statement fails. 
            *  Instead of crashing, the code safely falls down to this line and just returns the current UTC time. 
            *  This ensures that the application doesn't crash due to malformed date data. 
            */
            return DateTime.UtcNow;
        }
    }
}
