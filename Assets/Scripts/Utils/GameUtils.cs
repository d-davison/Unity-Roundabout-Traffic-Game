using UnityEngine;

namespace Utils
{
    public static class GameUtils
    {
        public static string MoneyPrefix = "$";

        public static string MoneyDisplayString(int money)
        {
            var minimizedScore = money / 1000;
            if (minimizedScore > 0)
            {
                return MoneyPrefix + minimizedScore.Visualise() + "K"; // $1,000K
            }
            else if (minimizedScore < 0)
            {
                return "-" + MoneyPrefix + (-minimizedScore).Visualise() + "K"; // -$1,000K
            }
            else
            {
                return MoneyPrefix + money; // $0 (no k)
            }
        }
    }
}
