using System;
using System.Collections.Generic;
using Managers;
using UnityEngine;
using UnityEngine.Pool;

namespace Money
{
    public class MoneySpawnController : MonoBehaviour
    {
        [SerializeField] private List<MoneyPickup> prefabs = new List<MoneyPickup>();
        [SerializeField] private MoneySpawnPhase[] spawnPhases;
        private Dictionary<MoneyPickupType, ObjectPool<MoneyPickup>> _moneyPickupPools = new Dictionary<MoneyPickupType, ObjectPool<MoneyPickup>>();
        private List<MoneyPickup> _activePickups = new List<MoneyPickup>();
        public List<MoneyPickup> ActivePickups => _activePickups;
        
        private bool _isPlaying = false;
        private float _timeToNextSpawn = 0;
        private GameState _gameState = GameState.Easy;
        
        private const int MaximumPickups = 15;

        public event Action OnPickupSpawned;
        public event Action<MoneyPickup> OnPickupDespawned;

        private void Start()
        {
            SceneManager.Instance.GameManager.OnCountDownStart += OnCountDownStart;
            SceneManager.Instance.GameManager.OnGameStart += OnGameStart;
            SceneManager.Instance.GameManager.OnGamePause += OnGamePause;
            SceneManager.Instance.GameManager.OnGameResume += OnGameResume;
            SceneManager.Instance.GameManager.OnGameEnd += OnGameEnd;
            SceneManager.Instance.GameManager.OnGameStateChanged += OnGameStateChanged;
            Initialise();
        }

        private void OnDestroy()
        {
            SceneManager.Instance.GameManager.OnCountDownStart -= OnCountDownStart;
            SceneManager.Instance.GameManager.OnGameStart -= OnGameStart;
            SceneManager.Instance.GameManager.OnGamePause -= OnGamePause;
            SceneManager.Instance.GameManager.OnGameResume -= OnGameResume;
            SceneManager.Instance.GameManager.OnGameEnd -= OnGameEnd;
        }

        private void Update()
        {
            if (!_isPlaying) return;

            if (_timeToNextSpawn > 0)
            {
                _timeToNextSpawn -= Time.deltaTime;
                return;
            }
            
            // Spawn more money
            SpawnMoney();
        }

        private void SpawnMoney()
        {
            MoneySpawnPhase phase = spawnPhases[(int)_gameState];
            _timeToNextSpawn = phase.GetTimeBetweenSpawns();
            int spawnAmount = phase.GetSpawnAmount();
            for (int i = 0; i < spawnAmount; i++)
            {
                MoneyPickupType target = phase.GetRandomMoneyType();
                Vector3 targetPositon = SceneManager.Instance.SpinnerController.GetRandomPositionOnBoard();
                ObjectPool<MoneyPickup> pool = _moneyPickupPools[target];
                MoneyPickup pickup = pool.Get();
                pickup.SpawnPickup();
                pickup.transform.position = targetPositon;
            }
            
            OnPickupSpawned?.Invoke();
        }

        public void ReleasePickup(MoneyPickup pickup)
        {
            _moneyPickupPools[pickup.Type].Release(pickup);

            if (_activePickups.Contains(pickup))
            {
                //This should not happen anymore, but leaving this fallback in because this bug was so painful
                Debug.LogWarning("Tried to release pickup but it's still in the active pickups");
                OnReleasePickup(pickup);
                return;
            }
            OnPickupDespawned?.Invoke(pickup);
        }
        
        private void OnCountDownStart()
        {
            _isPlaying = false;
            ReleaseAllPickups();
            SpawnMoney();
        }

        private void OnGameStart()
        {
            _isPlaying = true;
        }
        
        private void OnGamePause()
        {
            _isPlaying = false;
        }
        
        private void OnGameResume()
        {
            _isPlaying = true;
        }

        private void OnGameEnd()
        {
            _isPlaying = false;
        }
        
        private void OnGameStateChanged(GameState newGameState)
        {
            _gameState = newGameState;
        }

        private void Initialise()
        {
            foreach (var prefab in prefabs)
            {
                OnMoneyPickupLoaded(prefab.gameObject, true);
            }
        }

        private void OnMoneyPickupLoaded(GameObject loadedGameObject, bool loadedSuccessfully)
        {
            if (loadedSuccessfully)
            {
                var pickup = loadedGameObject.GetComponent<MoneyPickup>();
                MoneyPickupType type = pickup.Type;
                ObjectPool<MoneyPickup> pool = new ObjectPool<MoneyPickup>(
                    createFunc: () => CreatePickup(pickup),
                    actionOnGet: OnGetPickup,
                    actionOnRelease: OnReleasePickup,
                    actionOnDestroy: OnDestroyPickup,
                    collectionCheck: true,
                    defaultCapacity: 5,
                    maxSize: 50);
                _moneyPickupPools.Add(type, pool);
            }
            else
            {
                Debug.LogError("Failed to load money pickup");
            }
        }

        private void OnDestroyPickup(MoneyPickup pickup)
        {
            Destroy(pickup.gameObject);
        }

        private void OnGetPickup(MoneyPickup pickup)
        {
            pickup.SpawnPickup();
            _activePickups.Add(pickup);

            CheckForTooManyPickups();
        }

        private void OnReleasePickup(MoneyPickup pickup)
        {
            _activePickups.Remove(pickup);
            pickup.DespawnPickup();
            OnPickupDespawned?.Invoke(pickup);
        }

        private MoneyPickup CreatePickup(MoneyPickup prefab)
        {
            if (prefab == null)
            {
                Debug.LogError("Failed to create pickup");
                return null;
            }
            return Instantiate(prefab, transform);
        }
        
        private void CheckForTooManyPickups()
        {
            if (_activePickups.Count > MaximumPickups)
            {
                ReleasePickup(_activePickups[0]);
            }
        }
        
        private void ReleaseAllPickups()
        {
            while (_activePickups.Count > 0)
            {
                ReleasePickup(_activePickups[0]);
            }
        }
    }
}
