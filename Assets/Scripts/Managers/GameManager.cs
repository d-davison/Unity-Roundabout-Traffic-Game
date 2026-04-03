using System;
using System.Collections;
using System.Collections.Generic;
using Agents;
using Data;
using UnityEngine;

namespace Managers
{
    public class GameManager : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] [Range(1, 60)] private float easyTime = 25f;
        [SerializeField] [Range(1, 60)] private float mediumTime = 20f;
        [SerializeField] [Range(1, 60)] private float hardTime = 15f;        
        [SerializeField] private float gameLength;
        [SerializeField] private List<TimeLeftWarning> timeLeftWarnings = new List<TimeLeftWarning>();
        
        public event Action OnCountDownStart;
        public event Action OnGameStart;
        public event Action OnGamePause;
        public event Action OnGameResume;
        public event Action OnGameEnd;
        public event Action<GameState> OnGameStateChanged;
        public bool IsRoundActive => _isRoundActive;
        public float TimeLeft => gameLength - _currentRoundTime;

        private bool _isRoundActive = false;
        private bool _finalCountdownShown= false;
        private float _currentRoundTime = 0;
        private float _finalCountdownTime = 3;
        private GameState _currentGameState = GameState.Easy;
        
        private Dictionary<int, PlayerData> _playerStats = new Dictionary<int, PlayerData>();
        public Dictionary<int, PlayerData> PlayerStats => _playerStats;

        private const int BumpPunishment = -10000;

        public void StartGame()
        {
            if (_isRoundActive) return;
            StartCoroutine(StartGameCoroutine());
        }
        
        private IEnumerator StartGameCoroutine()
        {
            SceneManager.Instance.UIManager.TextDisplayPanel.DoStartCountdown();
            OnCountDownStart?.Invoke();
            
            _playerStats.Clear();
            var cars = SceneManager.Instance.AgentManager.Cars;
            foreach (var car in cars)
            {
                PlayerData newPlayerData = new PlayerData(car);
                _playerStats.Add(car.Id, newPlayerData);
            }
            
            foreach (var warning in timeLeftWarnings)
                warning.Shown = false;
            _finalCountdownShown = false;
            
            SceneManager.Instance.UIManager.StartGame();

            yield return new WaitForSeconds(3);
            
            _isRoundActive = true;
            _currentRoundTime = 0;
            _currentGameState = GameState.Easy;
            
            OnGameStart?.Invoke();
            OnGameStateChanged?.Invoke(GameState.Easy);
        }
        
        public void PauseGame()
        {
            Time.timeScale = 0;
            SceneManager.Instance.UIManager.PauseGame(); ;
            _isRoundActive = false;
            OnGamePause?.Invoke();
        }

        public void ResumeGame()
        {
            Time.timeScale = 1;
            SceneManager.Instance.UIManager.ResumeGame();
            _isRoundActive = true;
            OnGameResume?.Invoke();
        }

        public void EndGame()
        {
            _isRoundActive = false;
            OnGameEnd?.Invoke();
            SceneManager.Instance.UIManager.EndGame();
        }

        public void AddMoneyToAgent(int id, int amount)
        {
            _playerStats[id].AddMoney(amount);
        }
        
        public void RemoveMoneyFromAgent(int id, int amount)
        {
            _playerStats[id].RemoveMoney(amount);       
        }

        public void BumpPlayer(AgentBase bumper, AgentBase bumped)
        {
            var canBump = bumped.BumpAgent(bumper);

            if (canBump)
            {
                RemoveMoneyFromAgent(bumped.Id, BumpPunishment);
            }
        }

        private void SwitchGameState(GameState newGameState)
        {
            _currentGameState = newGameState;
            OnGameStateChanged?.Invoke(newGameState);
        }

        private void Update()
        {
            if (!_isRoundActive) return;
            
            UpdateCountdownCheck();
            
            UpdateRoundDifficulty();
        }

        private void UpdateRoundDifficulty()
        {
            _currentRoundTime += Time.deltaTime;
            switch (_currentGameState)
            {
                case GameState.Easy:
                    if (_currentRoundTime >= easyTime)
                    {
                        SwitchGameState(GameState.Medium);
                    }
                    break;
                case GameState.Medium:
                    if (_currentRoundTime >= easyTime + mediumTime)
                    {
                        SwitchGameState(GameState.Hard);
                    }
                    break;
                case GameState.Hard:
                    if (_currentRoundTime >= easyTime + mediumTime + hardTime)
                    {
                        EndGame();
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void UpdateCountdownCheck()
        {
            float timeLeft = gameLength - _currentRoundTime;
            foreach (var warning in timeLeftWarnings)
            {
                if (warning.Shown) continue;
                if (timeLeft <= warning.warningTime)
                {
                    warning.Shown = true;
                    SceneManager.Instance.UIManager.TextDisplayPanel.AnnounceSecondsLeft(warning.warningTime);
                }
            }

            if (_finalCountdownShown) return;
            if (timeLeft < _finalCountdownTime)
            {
                _finalCountdownShown = true;
                SceneManager.Instance.UIManager.TextDisplayPanel.DoEndCountdown();
            }
        }
        
        private void OnValidate()
        {
            gameLength = easyTime + mediumTime + hardTime;
        }
    }

    public enum GameState
    {
        Easy,
        Medium,
        Hard,
    }

    [System.Serializable]
    public class TimeLeftWarning
    {
        [NonSerialized] public bool Shown = false;
        public int warningTime = 0;
    }
}
