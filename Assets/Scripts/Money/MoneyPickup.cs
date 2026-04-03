using System;
using Agents;
using Managers;
using UnityEngine;

namespace Money
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Collider))]
    public class MoneyPickup : MonoBehaviour
    {
        [SerializeField] private MoneyPickupType type;
        public MoneyPickupType Type => type;

        private bool _collected = false;

        public void SpawnPickup()
        {
            gameObject.SetActive(true);
            _collected = false;
        }

        public void DespawnPickup()
        {
            gameObject.SetActive(false);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                AgentBase agent = other.GetComponent<AgentBase>();
                if (agent == null)
                {
                    Debug.LogError("Player is not an agent");
                    return;
                }
                
                if (_collected)
                {
                    //Debug.LogWarning($"Pickup {other.name} is already collected");
                    return;
                }
                
                _collected = true;
                SceneManager.Instance.GameManager.AddMoneyToAgent(agent.Id, Value());
                SceneManager.Instance.MoneySpawnController.ReleasePickup(this);
            }
        }

        private int Value()
        {
            switch (type)
            {
                case MoneyPickupType.Money1k:
                    return 1000;
                case MoneyPickupType.Money5k:
                    return 5000;
                case MoneyPickupType.Money10k:
                    return 10000;
                case MoneyPickupType.Money50k:
                    return 50000;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
