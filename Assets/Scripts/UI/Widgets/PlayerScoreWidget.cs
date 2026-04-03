using System.Collections;
using Data;
using DG.Tweening;
using Managers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace UI.Widgets
{
    public class PlayerScoreWidget : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text scoreText;
        
        [Header("Score Change Text")]
        [SerializeField] private TMP_Text scoreChangeText;
        [SerializeField] private Transform scoreChangeInitialTransform;
        [SerializeField] private Transform scoreChangeUnderTransform;
        
        [Header("Score Change Animation")]
        [SerializeField] [Range(0.1f, 2)] private float showChangeAmountDuration = 1f;
        [SerializeField] [Range(0.1f, 2)] private float moveUnderAnimationDuration = 0.5f;
        
        private PlayerData _playerData;
        private Coroutine _scoreChangeAnimationCoroutine;

        public void Configure(PlayerData playerData)
        {
            if (_playerData != null) 
                _playerData.OnMoneyChanged -= SetScore;
            
            background.color = playerData.AgentColor;
            SetScore(playerData.Money);
            _playerData = playerData;
            _playerData.OnMoneyChanged += SetScore;
            background.color = playerData.AgentColor;
        }

        private void OnDestroy()
        {
            if (_playerData == null) return;
            _playerData.OnMoneyChanged -= SetScore;
        }

        private void SetScore(int score)
        {
            scoreText.text = GameUtils.MoneyDisplayString(score);
        }
        
        private void SetScore(int oldScore, int scoreChange, int newScore)
        {
            if (_scoreChangeAnimationCoroutine != null)
            {
                StopCoroutine(_scoreChangeAnimationCoroutine);
                _scoreChangeAnimationCoroutine = null;
            }
            
            _scoreChangeAnimationCoroutine = StartCoroutine(ChangeScoreAnimation(oldScore, scoreChange, newScore));
        }
        
        private IEnumerator ChangeScoreAnimation(int oldScore, int scoreChange, int newScore)
        {
            scoreText.text = GameUtils.MoneyDisplayString(oldScore);
            scoreChangeText.text = GameUtils.MoneyDisplayString(scoreChange);
            scoreChangeText.transform.position = scoreChangeInitialTransform.position;
            scoreChangeText.gameObject.SetActive(true);
            
            yield return new WaitForSeconds(showChangeAmountDuration);
            
            scoreChangeText.transform.DOMoveY(scoreChangeUnderTransform.transform.position.y, moveUnderAnimationDuration);
            
            yield return new WaitForSeconds(moveUnderAnimationDuration / 2);
            
            scoreChangeText.gameObject.SetActive(false);
            scoreText.text = GameUtils.MoneyDisplayString(newScore);
        }
    }
}
