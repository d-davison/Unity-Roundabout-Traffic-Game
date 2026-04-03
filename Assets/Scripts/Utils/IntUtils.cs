using System;
using System.Globalization;

namespace Utils
{
    public static class IntUtils
    {
        private static readonly NumberFormatInfo CommaFormat = CultureInfo.InvariantCulture.NumberFormat;
        
        public static string Visualise(this int value)
        {
            return value.ToString("#,0", CommaFormat);
        }
        
        public static string PositionSuffix(this int number)
        {
            int n = Math.Abs(number);
            int lastTwo = n % 100;

            if (lastTwo >= 11 && lastTwo <= 13)
                return "th";

            switch (n % 10)
            {
                case 1: return "st";
                case 2: return "nd";
                case 3: return "rd";
                default: return "th";
            }
        }
    }
}
