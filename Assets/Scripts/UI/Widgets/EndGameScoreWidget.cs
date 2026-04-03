using Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace UI.Widgets
{
    public class EndGameScoreWidget : MonoBehaviour
    {
        [SerializeField] private TMP_Text positionText;
        [SerializeField] private Image image;
        [SerializeField] private TMP_Text scoreText;

        public void Configure(PlayerData playerData, int position)
        {
            positionText.text = $"{position}<sup>{position.PositionSuffix()}</sup>";
            scoreText.text = GameUtils.MoneyDisplayString(playerData.Money);
            image.color = playerData.AgentColor;
        }
    }
}
