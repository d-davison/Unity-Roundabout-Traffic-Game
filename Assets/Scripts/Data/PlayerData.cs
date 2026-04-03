using System;
using Agents;
using UnityEngine;

namespace Data
{
    public class PlayerData
    {
        public int Id {get; private set;}
        public AgentType AgentType {get; private set;}
        public Color AgentColor {get; private set;}
        public int Money {get; private set;}
        public AgentBase Agent {get; private set;}
        
        public event Action<int, int, int> OnMoneyChanged;
        
        public PlayerData(AgentBase agentBase)
        {
            Id = agentBase.Id;
            AgentType = agentBase.AgentType;
            AgentColor = agentBase.Color;
            Money = 0;
            Agent = agentBase;
        }

        public void AddMoney(int amount)
        {
            int oldValue = Money;
            Money += amount;
            if (oldValue != Money)
                OnMoneyChanged?.Invoke(oldValue, amount, Money);
        }
        
        public void RemoveMoney(int amount)
        {
            int oldValue = Money;
            Money -= amount;
            if (Money < 0)
                Money = 0;
            if (oldValue != Money)
                OnMoneyChanged?.Invoke(oldValue, amount, Money);
        }
    }
}
