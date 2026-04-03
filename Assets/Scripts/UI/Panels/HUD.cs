using System.Collections.Generic;
using Data;
using Managers;
using TMPro;
using UI.Widgets;
using UnityEngine;

namespace UI.Panels
{
    public class HUD : BasePanel
    {
        [Header("HUD")]
        [SerializeField] private List<PlayerScoreWidget> playerScoreWidgets = new List<PlayerScoreWidget>();
        [SerializeField] private TMP_Text timeLeftLabel;
        [SerializeField] private TMP_Text moneyCountLabel;

        private const string TimeLeftSuffix = "s left";

        public override void Show()
        {
            base.Show();
            
            ConfigureWidgets();
        }

        public override void Hide()
        {
            base.Hide();
        }

        public void PauseGame()
        {
            SceneManager.Instance.GameManager.PauseGame();
        }

        private void Update()
        {
            int timeLeft = Mathf.RoundToInt(SceneManager.Instance.GameManager.TimeLeft);
            timeLeftLabel.text = $"{timeLeft}{TimeLeftSuffix}";
            
            moneyCountLabel.text = SceneManager.Instance.MoneySpawnController.ActivePickups.Count.ToString() + " active pickups";
        }

        private void ConfigureWidgets()
        {
            Dictionary<int, PlayerData> playerStats = SceneManager.Instance.GameManager.PlayerStats;
            for (int i = 0; i < playerScoreWidgets.Count; i++)
            {
                PlayerScoreWidget playerScoreWidget = playerScoreWidgets[i];
                PlayerData data = playerStats[i];
                playerScoreWidget.Configure(data);
            }
        }
    }
}
