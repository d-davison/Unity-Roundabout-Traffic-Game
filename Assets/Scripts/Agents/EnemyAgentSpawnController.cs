using System.Collections.Generic;
using Managers;
using Spinner;
using UnityEngine;

namespace Agents
{
    public class EnemyAgentSpawnController : MonoBehaviour
    {
        [SerializeField] [Range(1, 8)] private float spawnInterval = 4;
        
        private bool _isSpawning = false;
        private float _spawnTimer;
        
        private AgentManager _agentManager;
        private SpinnerController _spinnerController;
        private List<Waypoint> _spawnLocations;
        
        public void StartSpawning()
        {
            _isSpawning = true;
            _spawnTimer = spawnInterval;
            _agentManager = SceneManager.Instance.AgentManager;
            _spinnerController = SceneManager.Instance.SpinnerController;
            _spawnLocations = _spinnerController.GetAllSpawnLocations();
        }

        public void EndSpawning()
        {
            _isSpawning = false;
        }
        
        private void Update()
        {
            if (!_isSpawning)
                return;

            if (_spawnTimer > 0)
            {
                _spawnTimer -= Time.deltaTime;
                
                if (_spawnTimer <= 0)
                    SpawnNewEnemy();
            }
        }

        private void SpawnNewEnemy()
        {
            _spawnTimer = spawnInterval;
            AgentEnemy enemy = (AgentEnemy)_agentManager.GetEnemy();
            int randomSpawnLocationValue = Random.Range(0, _spawnLocations.Count);
            Waypoint randomSpawnLocation = _spawnLocations[randomSpawnLocationValue];
            Waypoint nextWaypoint = randomSpawnLocation.GetNextWaypoint();
            enemy.SpawnAgent(randomSpawnLocation.transform.position);
            enemy.transform.LookAt(nextWaypoint.transform);
            enemy.SetTargetWaypoint(nextWaypoint);
        }
    }
}
