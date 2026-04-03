using System;
using UnityEngine;

namespace Agents
{
    public static class AgentColors
    {
        public static Color GetColor(AgentGraphicsType graphicsType)
        {
            switch (graphicsType)
            {
                case AgentGraphicsType.OrangeCar:
                    return new Color32(255, 140, 0, 255);
                case AgentGraphicsType.BlueCar:
                    return new Color32(135, 206, 250, 255);
                case AgentGraphicsType.YellowCar:
                    return Color.yellow;
                case AgentGraphicsType.PinkCar:
                    return new Color32(194, 24, 91, 255);
                case AgentGraphicsType.Truck:
                    return Color.grey;
                default:
                    throw new ArgumentOutOfRangeException(nameof(graphicsType), graphicsType, null);
            }
        }
    }
}