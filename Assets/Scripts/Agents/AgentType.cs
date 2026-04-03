namespace Agents
{
    public enum AgentType
    {
        /// <summary>
        /// Playable agents are the ones that can be controlled by the player
        /// </summary>
        Playable,
        /// <summary>
        /// Non-playable agents are the ones that are not controlled by the player
        /// </summary>
        NonPlayable,
        /// <summary>
        /// Enemy agents are agents that can attack both playable and non playable agents
        /// </summary>
        Enemy,
    }
}
