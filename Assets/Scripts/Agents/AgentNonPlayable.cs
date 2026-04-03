using System;
using System.Collections.Generic;
using Managers;
using Money;
using UnityEngine;

namespace Agents
{
    /// <summary>
    /// Enemy agent that roams around and collects money
    /// </summary>
    public class AgentNonPlayable : AgentBase
    {
        [Header("Non-Playable Agent Configuration")]
        [SerializeField] private bool log = false;
        private AgentNonPlayableSettings _settings;
        
        private MoneyPickup _closestPickup;
        
        private bool _isIdling = false;
        
        public override void SpawnAgent(Vector3 position)
        {
            base.SpawnAgent(position);

            SceneManager.Instance.MoneySpawnController.OnPickupSpawned += NewPickupsSpawned;
            SceneManager.Instance.MoneySpawnController.OnPickupDespawned += PickupDespawned;
        }

        public override void DespawnAgent()
        {
            base.DespawnAgent();
            
            SceneManager.Instance.MoneySpawnController.OnPickupSpawned -= NewPickupsSpawned;
            SceneManager.Instance.MoneySpawnController.OnPickupDespawned -= PickupDespawned;
        }

        public void ConfigureAgentSettings(AgentNonPlayableSettings settings)
        {
            _settings = settings;
        }

        protected override void ReEnableDriving()
        {
            base.ReEnableDriving();
            
            FindNextTarget();
        }

        protected override void Update()
        {
            base.Update();

            UpdateIdleState();
            //ManuallyCheckForPickups();
            //CheckForInactiveTarget(); //Bug where Agent would get stuck on disabled pickup
        }

        private void PickupDespawned(MoneyPickup obj)
        {
            if (_closestPickup == obj)
            {
                FindNextTarget();
            }
        }

        private void FindNextTarget()
        {
            if (_settings == null) return;
            
            List<MoneyPickup> activePickups = SceneManager.Instance.MoneySpawnController.ActivePickups;
            if (activePickups.Count == 0)
            {
                _isIdling = true;
                
                // idle wander, nothing to pickup
                switch (_settings.idleState)
                {
                    case IdleState.Wander:
                        Wander();
                        break;
                    case IdleState.Centre:
                        Centre();
                        break;
                    case IdleState.Still:
                        Still();
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
            else
            {
                _isIdling = false;
                
                // attack! head to pickup money
                switch (_settings.attackState)
                {
                    case AttackState.Closest:
                        HeadToClosest(activePickups);
                        break;
                    case AttackState.Highest:
                        HeadToHighest(activePickups);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }
        
        private void NewPickupsSpawned()
        {
            FindNextTarget();
        }

        private void Wander()
        {
            var randomPosition = SceneManager.Instance.SpinnerController.GetRandomPositionOnBoard();
            navMeshAgent.SetDestination(randomPosition);
        }

        private void Centre()
        {
            navMeshAgent.SetDestination(Vector3.zero);
        }
        
        private void Still()
        {
            navMeshAgent.SetDestination(transform.position);
        }

        private void HeadToClosest(List<MoneyPickup> activePickups)
        {
            _closestPickup = GetClosestPickupFromList(activePickups);
            navMeshAgent.SetDestination(_closestPickup.transform.position);
        }

        private void HeadToHighest(List<MoneyPickup> activePickups)
        {
            int highestType = (int)MoneyPickupType.Money1k;
            List<MoneyPickup> highestPickups = new List<MoneyPickup>();
                
            foreach (MoneyPickup pickup in activePickups)
            {
                int type = (int)pickup.Type;
                if (type == highestType)
                {
                    highestPickups.Add(pickup);
                }
                else if (type > highestType)
                {
                    highestPickups.Clear();
                    highestPickups.Add(pickup);
                    highestType = type;
                }
            }
                
            _closestPickup = GetClosestPickupFromList(highestPickups);
            navMeshAgent.SetDestination(_closestPickup.transform.position);
        }

        private MoneyPickup GetClosestPickupFromList(List<MoneyPickup> activePickups)
        {
            if (activePickups.Count == 0)
                return null;
            
            MoneyPickup closestPickup = activePickups[0];
            float closestDistance = Vector3.Distance(closestPickup.transform.position, transform.position);

            foreach (MoneyPickup pickup in activePickups)
            {
                float distance = Vector3.Distance(pickup.transform.position, transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestPickup = pickup;
                }
            }
            
            return closestPickup;
        }
        
        private void UpdateIdleState()
        {
            if (!_isIdling) return;

            if (_settings.idleState == IdleState.Wander)
            {
                if (navMeshAgent.remainingDistance <= AgentStoppingDistance)
                {
                    FindNextTarget();
                }
            }
        }

        private void ManuallyCheckForPickups()
        {
            if (!_isIdling) return; 
            List<MoneyPickup> activePickups = SceneManager.Instance.MoneySpawnController.ActivePickups;
            if (log)
                Debug.Log($"Was idling but found {activePickups.Count} active pickups");
            if (activePickups.Count != 0)
            {
                FindNextTarget();
                if (log)
                    Debug.Log($"Was idling but found {activePickups.Count} active pickups");
            }
        }

        private void CheckForInactiveTarget()
        {
            if (_closestPickup == null) return;
            if (!_closestPickup.isActiveAndEnabled)
            {
                if (log)
                    Debug.Log($"Closest pickup {_closestPickup.name} is inactive, finding new target");
                FindNextTarget();
            }
        }
    }
}
