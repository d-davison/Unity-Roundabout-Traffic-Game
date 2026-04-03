using UnityEngine;

namespace Spinner
{
    public class Waypoint : MonoBehaviour
    {
        [SerializeField] private WaypointType type;
        public WaypointType Type => type;
        
        [SerializeField] private Waypoint nextWaypoint;
        public Waypoint GetNextWaypoint() => nextWaypoint;
        
        [SerializeField] private Waypoint secondaryNextWaypoint;
        public Waypoint GetSecondaryNextWaypoint() => secondaryNextWaypoint;

        public void Configure(WaypointType newType, Waypoint newNextWaypoint, Waypoint newSecondaryNextWaypoint = null)
        {
            type = newType;
            nextWaypoint = newNextWaypoint;
            secondaryNextWaypoint = newSecondaryNextWaypoint;
        }
        
        #if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            string iconName = type switch
            {
                WaypointType.Spawn => "sv_label_0",
                WaypointType.Wait => "sv_label_1",
                WaypointType.Continue => "sv_label_2",
                WaypointType.Decision => "sv_label_3",
                WaypointType.Despawn => "sv_label_4",
                _ => "sv_label_0"
            };

            Gizmos.DrawIcon(transform.position, iconName, true);
        }
        #endif
    }
}
