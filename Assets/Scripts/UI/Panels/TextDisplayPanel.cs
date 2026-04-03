using System.Collections.Generic;
using UI.Widgets;
using UnityEngine;

namespace UI.Panels
{
    public class TextDisplayPanel : BasePanel
    {
        [Header("Text Display")]
        [SerializeField] private TextPulseWidget countdownWidget;
        [SerializeField] private TextPulseWidget announcementWidget;

        private static readonly List<string> StartCountdown = new List<string>() { "3", "2", "1", "GO!" };
        private static readonly List<string> EndCountdown = new List<string>() { "3", "2", "1" };
        private static readonly string SecondsLeftSuffix = " Seconds Remaining!";

        public void DoStartCountdown()
        {
            countdownWidget.PulseTexts(StartCountdown);
        }

        public void DoEndCountdown()
        {
            countdownWidget.PulseTexts(EndCountdown);
        }

        public void AnnounceSecondsLeft(int seconds)
        {
            announcementWidget.PulseText($"{seconds} {SecondsLeftSuffix}");
        }
    }
}