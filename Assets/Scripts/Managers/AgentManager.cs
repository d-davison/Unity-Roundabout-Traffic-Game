using System;
using System.Collections.Generic;
using Agents;
using Spinner;
using UnityEngine;
using UnityEngine.Pool;

namespace Managers
{
    public class AgentManager : MonoBehaviour
    {
        [Header("Project References")]
        [SerializeField] private AgentBase playableAgentPrefab;
        [SerializeField] private AgentBase nonPlayableAgentPrefab;
        [SerializeField] private AgentBase enemyAgentPrefab;
        
        [Header("Agent Configuration")]
        [SerializeField] private List<AgentSpawnDefinition> playableDefinitions = new List<AgentSpawnDefinition>();
        [SerializeField] private List<AgentSpawnDefinition> nonPlayableDefinitions = new List<AgentSpawnDefinition>();
        [SerializeField] private AgentSpawnDefinition enemySpawnDefinition;
        [SerializeField] private EnemyAgentSpawnController enemyAgentSpawnController;
        
        [Header("Agents")]
        [SerializeField] private List<AgentBase> agentPrefabs;

        private List<AgentBase> _cars;
        public List<AgentBase> Cars => _cars;
        private ObjectPool<AgentBase> _enemyPool;
        private List<AgentBase> _trucks = new List<AgentBase>();

        private const int NonPlayableAgents = 2;

        private void OnCountDownStart()
        {
            Initialise();
            StopCars();
        }
        
        private void OnGameStart()
        {
            StartCars();
            enemyAgentSpawnController.StartSpawning();
        }
        
        private void OnGamePause()
        {
            StopCars();
        }
        
        private void OnGameResume()
        {
            StartCars();
        }
        
        private void OnGameEnd()
        {
            StopCars();
            StopTrucks();
            enemyAgentSpawnController.EndSpawning();
        }

        private void StopTrucks()
        {
            foreach (var truck in _trucks)
            {
                truck.enabled = false;
            }
        }

        private void StopCars()
        {
            foreach (var car in _cars)
            {
                car.enabled = false;
            }
        }

        private void StartCars()
        {
            foreach (var car in _cars)
            {
                car.enabled = true;
            }
        }
        
        private void Start()
        {
            SceneManager.Instance.GameManager.OnCountDownStart += OnCountDownStart;
            SceneManager.Instance.GameManager.OnGameStart += OnGameStart;
            SceneManager.Instance.GameManager.OnGamePause += OnGamePause;
            SceneManager.Instance.GameManager.OnGameResume += OnGameResume;
            SceneManager.Instance.GameManager.OnGameEnd += OnGameEnd;
        }

        private void OnDestroy()
        {
            SceneManager.Instance.GameManager.OnCountDownStart -= OnCountDownStart;
            SceneManager.Instance.GameManager.OnGameStart -= OnGameStart;
            SceneManager.Instance.GameManager.OnGamePause -= OnGamePause;
            SceneManager.Instance.GameManager.OnGameResume -= OnGameResume;
            SceneManager.Instance.GameManager.OnGameEnd -= OnGameEnd;
        }

        private void Initialise()
        {
            InitialiseCars();
            InitialiseTrucks();
        }

        public AgentBase GetEnemy()
        {
            var enemy = _enemyPool.Get();
            _trucks.Add(enemy);
            return enemy;
        }

        public void ReleaseEnemy(AgentBase agentBase)
        {
            if (_trucks.Contains(agentBase))
                _trucks.Remove(agentBase);
            _enemyPool.Release(agentBase);
        }

        private void InitialiseCars()
        {
            if (_cars != null)
            {
                foreach (var car in _cars)
                {
                    car.DespawnAgent();
                    Destroy(car.gameObject);
                }
            }
            
            _cars = new List<AgentBase>();

            List<Waypoint> targetTransforms = SceneManager.Instance.SpinnerController.GetAllSpawnLocations();
            
            int randomPlayable = UnityEngine.Random.Range(0, playableDefinitions.Count);
            AgentSpawnDefinition targetPlayableDefinition = playableDefinitions[randomPlayable];
            
            int randomSpawnPosition = UnityEngine.Random.Range(0, targetTransforms.Count);
            var targetPlayableTransform = targetTransforms[randomSpawnPosition];

            int id = 0;
            var playableCar = CreateAndSetupAgent(id, targetPlayableDefinition, targetPlayableTransform.transform);
            _cars.Add(playableCar);
            targetTransforms.RemoveAt(randomSpawnPosition);
            id++;
            
            var nonPlayableDefinitionsCopy = new List<AgentSpawnDefinition>(nonPlayableDefinitions);

            for (int i = 0; i < NonPlayableAgents; i++)
            {
                int randomNonPlayable = UnityEngine.Random.Range(0, nonPlayableDefinitionsCopy.Count);
                AgentSpawnDefinition targetNonPlayableDefinition = nonPlayableDefinitionsCopy[randomNonPlayable];
            
                int randomNonPlayableSpawnPosition = UnityEngine.Random.Range(0, targetTransforms.Count);
                Waypoint targetNonPlayableTransform = targetTransforms[randomNonPlayableSpawnPosition];
            
                AgentBase car = CreateAndSetupAgent(id, targetNonPlayableDefinition, targetNonPlayableTransform.transform);
                AgentNonPlayable nonPlayableCar = (AgentNonPlayable)car;
                nonPlayableCar.ConfigureAgentSettings(targetNonPlayableDefinition.AgentNonPlayableSettings);
                _cars.Add(car);
                id++;
                targetTransforms.RemoveAt(randomNonPlayableSpawnPosition);
                nonPlayableDefinitionsCopy.RemoveAt(randomNonPlayable);
            }
        }

        private void InitialiseTrucks()
        {
            if (_enemyPool == null)
            {
                _enemyPool = new ObjectPool<AgentBase>(
                    createFunc: CreateEnemy,
                    actionOnGet: OnGetEnemy,
                    actionOnRelease: OnReleaseEnemy,
                    actionOnDestroy: OnDestroyEnemy,
                    collectionCheck: false,
                    defaultCapacity: 5,
                    maxSize: 50
                );
            }

            while (_trucks.Count > 0)
            {
                var truck = _trucks[0];
                ReleaseEnemy(truck);
                truck.enabled = true;
            }
        }

        private AgentBase CreateEnemy()
        {
            AgentBase prefab = GetAgentPrefabByType(enemySpawnDefinition.AgentType);
            AgentBase enemy = Instantiate(prefab, transform);
            enemy.ConfigureAgent(0, enemySpawnDefinition.Graphics, enemySpawnDefinition.GraphicsType);
            return enemy;
        }
        
        private void OnGetEnemy(AgentBase item)
        {
            item.SpawnAgent(transform.position);
        }
        
        private void OnReleaseEnemy(AgentBase item)
        {
            item.DespawnAgent();
        }
        
        private void OnDestroyEnemy(AgentBase item)
        {
            Destroy(item.gameObject);
        }
        
        private AgentBase CreateAndSetupAgent(int id, AgentSpawnDefinition definition, Transform targetTransform)
        {
            var car = Instantiate(GetAgentPrefabByType(definition.AgentType), transform);
            car.SpawnAgent(targetTransform.position);
            car.ConfigureAgent(id, definition.Graphics,  definition.GraphicsType);
            return car;
        }

        private AgentBase GetAgentPrefabByType(AgentType agentType)
        {
            switch (agentType)
            {
                case AgentType.Playable:
                    return playableAgentPrefab;
                case AgentType.NonPlayable:
                    return nonPlayableAgentPrefab;
                case AgentType.Enemy:
                    return enemyAgentPrefab;
                default:
                    throw new ArgumentOutOfRangeException(nameof(agentType), agentType, null);
            }
        }
    }
}
