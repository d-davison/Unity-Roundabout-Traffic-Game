using UnityEngine;

namespace Agents
{
    [CreateAssetMenu(fileName = "AgentSpawnDefinition", menuName = "Scriptable Objects/AgentSpawnDefinition")]
    public class AgentSpawnDefinition : ScriptableObject
    {
        public AgentType AgentType;
        public AgentGraphicsType GraphicsType;
        public AgentNonPlayableSettings AgentNonPlayableSettings;
    }
}
