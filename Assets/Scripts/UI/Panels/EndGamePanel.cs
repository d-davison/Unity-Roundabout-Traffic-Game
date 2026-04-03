using System.Collections.Generic;
using System.Linq;
using Data;
using Managers;
using TMPro;
using UI.Widgets;
using UnityEngine;
using Utils;

namespace UI.Panels
{
    public class EndGamePanel : BasePanel
    {
        [Header("End Game")]
        [SerializeField] private TMP_Text endGameText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private List<EndGameScoreWidget> scores = new List<EndGameScoreWidget>();

        public override void Show()
        {
            base.Show();

            var playerStats = SceneManager.Instance.GameManager.PlayerStats;
            var positions = playerStats.Values
                .OrderByDescending(p => p.Money)
                .ToList();

            if (positions[0].Id == 0)
            {
                endGameText.text = "You Win!";
            }
            else if (positions[1].Id == 0)
            {
                endGameText.text = "You finished 2nd!";
            }
            else if (positions[2].Id == 0)
            {
                endGameText.text = "You finished 3rd!";
            }
            else
            {
                endGameText.text = "You lost!"; // Shouldn't be the case for now but a nice fallback
            }
            scoreText.text = "You earned " + GameUtils.MoneyDisplayString(playerStats[0].Money);

            for (int i = 0; i < positions.Count; i++)
            {
                var playerData = positions[i];
                var scoreWidget  = scores[i];
                int position = i + 1;
                
                scoreWidget.Configure(playerData, position);
            }
        }


        public void PlayAgain()
        {
            SceneManager.Instance.GameManager.StartGame();
        }
    }
}
