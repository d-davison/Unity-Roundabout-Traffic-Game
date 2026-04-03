using System.Collections.Generic;
using Managers;
using UnityEngine;

namespace Money
{
    [System.Serializable]
    public class MoneySpawnPhase
    {
        [SerializeField] private GameState gameState;
        [Range(1, 5)] public float minTimeBetweenSpawns = 2;
        [Range(1, 5)] public float maxTimeBetweenSpawns = 4;
        [Range(1, 5)] public int minSpawnAmount = 1;
        [Range(1, 5)] public int maxSpawnAmount = 5;
        public List<WeightedMoney> availableMoney = new List<WeightedMoney>();
        
        public float GetTimeBetweenSpawns()
        {
            return Random.Range(minTimeBetweenSpawns, maxTimeBetweenSpawns);
        }
        
        public int GetSpawnAmount()
        {
            return Random.Range(minSpawnAmount, maxSpawnAmount);
        }
        
        public MoneyPickupType GetRandomMoneyType()
        {
            int totalWeight = 0;
            foreach (WeightedMoney money in availableMoney)
            {
                totalWeight += money.weight;
            }
            
            int randomNumber = Random.Range(0, totalWeight);
            int currentWeight = 0;
            foreach (WeightedMoney money in availableMoney)
            {
                currentWeight += money.weight;
                if (randomNumber < currentWeight)
                    return money.type;
            }
            return availableMoney[^1].type;
        }
        
        private void OnValidate()
        {
            if (minTimeBetweenSpawns > maxTimeBetweenSpawns)
                maxTimeBetweenSpawns = minTimeBetweenSpawns;
            
            if (minSpawnAmount > maxSpawnAmount)
                maxSpawnAmount = minSpawnAmount;
        }
    }

    [System.Serializable]
    public class WeightedMoney
    {
        public int weight;
        public MoneyPickupType type;
    }
}
