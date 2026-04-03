using UnityEngine;

namespace Agents
{
    [System.Serializable]
    public class AgentNonPlayableSettings
    {
        public IdleState idleState = IdleState.Wander;
        public AttackState attackState = AttackState.Closest;
        [Range(10, 1000)] public float reactionTimeMs = 300f;
    }
    
    public enum IdleState
    {
        Wander,
        Centre,
        Still,
    }

    public enum AttackState
    {
        Closest,
        Highest,
    }
}
