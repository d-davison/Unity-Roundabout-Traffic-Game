using System;
using Managers;
using Spinner;
using UnityEngine;

namespace Agents
{
    /// <summary>
    /// Truck agent that moves across the map and DOESNT collects money
    /// </summary>
    public class AgentEnemy : AgentBase
    {
        private Waypoint _targetWaypoint;
        
        private static readonly float DistanceThreshold = 0.6f; // Must be bigger than AgentBase.DistanceThreshold
        private static readonly float ChanceToTurn = 0.5f;
        private static readonly int MaxExistsToMiss = 3;

        private int _currentMissedExists = 0;

        public void SetTargetWaypoint(Waypoint targetWaypoint)
        {
            if (_targetWaypoint == null)
            {
                // Face the way of the next waypoint, only if this is the first waypoint
                var nextWaypoint = targetWaypoint.GetNextWaypoint();
                if (nextWaypoint != null)
                {
                    transform.LookAt(nextWaypoint.transform);
                }
            }
            
            _targetWaypoint = targetWaypoint;
            navMeshAgent.SetDestination(targetWaypoint.transform.position);
            
            var currentPosition = transform.position;
            var targetPosition = _targetWaypoint.transform.position;
            Debug.DrawRay(currentPosition, targetPosition, Color.green, 1);
        }

        public override void SpawnAgent(Vector3 position)
        {
            base.SpawnAgent(position);
            
            _currentMissedExists = 0;
            _targetWaypoint = null;
        }

        protected override void Update()
        {
            base.Update();

            if (_targetWaypoint == null)
            {
                Debug.LogError("No target waypoint set");
                return;
            }
            
            if (navMeshAgent.remainingDistance < DistanceThreshold)
            {
                switch (_targetWaypoint.Type)
                {
                    case WaypointType.Spawn:
                    case WaypointType.Continue:
                        SetTargetWaypoint(_targetWaypoint.GetNextWaypoint());
                        break;
                    case WaypointType.Wait:
                        SetTargetWaypoint(_targetWaypoint.GetNextWaypoint()); //TODO waiting logic
                        break;
                    case WaypointType.Decision:
                        if (_currentMissedExists >= MaxExistsToMiss)
                        {
                            SetTargetWaypoint(_targetWaypoint.GetSecondaryNextWaypoint());
                        }
                        else
                        {
                            _currentMissedExists++;
                            
                            float chance = UnityEngine.Random.Range(0f, 1f);
                            if (chance < ChanceToTurn)
                            {
                                SetTargetWaypoint(_targetWaypoint.GetSecondaryNextWaypoint());
                            }
                            else
                            {
                                SetTargetWaypoint(_targetWaypoint.GetNextWaypoint());
                            }
                        }
                        break;
                    case WaypointType.Despawn:
                        _targetWaypoint = null;
                        SceneManager.Instance.AgentManager.ReleaseEnemy(this);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                var player = other.gameObject.GetComponent<AgentBase>();
                if (player)
                {
                    SceneManager.Instance.GameManager.BumpPlayer(this, player);
                }
                else
                {
                    Debug.LogError("Player is not an agent");
                }
            }
        }

        private void OnValidate()
        {
            if (DistanceThreshold < AgentStoppingDistance)
            {
                // Make sure AgentEnemy.DistanceThreshold is bigger than AgentBase.DistanceThreshold
                Debug.LogError($"Distance Threshold {DistanceThreshold} is smaller than AgentStoppingDistance {AgentStoppingDistance}");
            }
        }
    }
}
