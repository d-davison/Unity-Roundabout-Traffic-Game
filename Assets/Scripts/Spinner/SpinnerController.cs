using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;

namespace Spinner
{
    /// <summary>
    /// Holds information about the spinner including spawn points and size.
    /// </summary>
    public class SpinnerController : MonoBehaviour
    {
        [Header("Spinner Settings")]   
        [SerializeField] [Range(1, 10)] private float size = 5.5f;
        [SerializeField] [Range(0.1f, 3)] private float roadWidth = 0.4f;
        [SerializeField] [Range(1, 10)] private float waitingRadius = 4f;
        [SerializeField] [Range(1, 10)] private float roundaboutRadius = 3f;
        [SerializeField] [Range(8, 24)] private int roundaboutSteps = 24;
        [SerializeField] private Transform waypointsParent;
        
        [Header("Generated Spawn Locations")]
        [SerializeField] private List<Waypoint> waypoints = new List<Waypoint>();

        public List<Waypoint> GetAllSpawnLocations()
        {
            var spawnLocations = new List<Waypoint>();
            foreach (var waypoint in waypoints)
            {
                if (waypoint.Type == WaypointType.Spawn)
                    spawnLocations.Add(waypoint);
            }
            return spawnLocations;
        }

        public Vector3 GetRandomPositionOnBoard()
        {
            bool insideCircle = false;
            float x = 0;
            float z = 0;
            while (!insideCircle)
            {
                x = UnityEngine.Random.Range(-size, size);
                z = UnityEngine.Random.Range(-size, size);
                insideCircle = (x * x * z * z) < (size * size); // little bit of pythag
            }
            return new Vector3(x, 0, z);
        }

        public bool IsInsideCircle(Vector3 position)
        {
            return (position.x * position.x * position.z * position.z) < (size * size);
        }

        public Vector3 GetClosestPointOnCircumference(Vector3 position)
        {
            Vector2 twoDimension = new Vector2(position.x, position.z);
            Vector2 clamped = Vector2.ClampMagnitude(twoDimension, size);
            Vector3 circumferencePoint = new Vector3(clamped.x, 0, clamped.y);
            return circumferencePoint;
        }
        
#if UNITY_EDITOR
        /// <summary>
        /// Generates spawn locations for the spinner based on size variable. Right click and select this function to generate.
        /// </summary>
        [ContextMenu("Generate Spawn Locations")]
        private void GenerateSpawnLocations()
        {
            // Remove old spawn locations
            foreach (var waypoint in waypoints)
            {
                if (waypoint != null)
                    DestroyImmediate(waypoint.gameObject);
            }
            waypoints.Clear();
            
            // Create the roundabout
            GenerateRoundaboutWaypoints();

            // Create ways out
            CreateWaysOutAndWaysIn();

            // Dirty
            EditorUtility.SetDirty(this);
        }

        /// <summary>
        /// Creates the ways in (left hand side of the road leading up to the roundabout)
        /// </summary>
        private void CreateWaysIn()
        {
            waypoints.Add(CreateNewWaypoint(new Vector3(waitingRadius, 0, -roadWidth), 1, WaypointType.Wait));
            waypoints.Add(CreateNewWaypoint(new Vector3(size, 0, -roadWidth), 1, WaypointType.Spawn, waypoints[^1]));
            
            waypoints.Add(CreateNewWaypoint(new Vector3(roadWidth, 0, waitingRadius), 2, WaypointType.Wait));
            waypoints.Add(CreateNewWaypoint(new Vector3(roadWidth, 0, size), 2, WaypointType.Spawn, waypoints[^1]));
            
            waypoints.Add(CreateNewWaypoint(new Vector3(-waitingRadius, 0, roadWidth), 3, WaypointType.Wait));
            waypoints.Add(CreateNewWaypoint(new Vector3(-size, 0, roadWidth), 3, WaypointType.Spawn, waypoints[^1]));
            
            waypoints.Add(CreateNewWaypoint(new Vector3(-roadWidth, 0, -waitingRadius), 4, WaypointType.Wait));
            waypoints.Add(CreateNewWaypoint(new Vector3(-roadWidth, 0, -size), 4, WaypointType.Spawn, waypoints[^1]));
        }

        /// <summary>
        /// Creates the ways out and in. 
        /// </summary>
        private void CreateWaysOutAndWaysIn()
        {
            var wayOutEast = CreateWayOut(new Vector3(waitingRadius, 0, roadWidth), new Vector3(size, 0, roadWidth));
            var wayOutSouth = CreateWayOut(new Vector3(roadWidth, 0, -waitingRadius), new Vector3(roadWidth, 0, -size));
            var wayOutWest = CreateWayOut(new Vector3(-waitingRadius, 0, -roadWidth), new Vector3(-size, 0, -roadWidth));
            var wayOutNorth = CreateWayOut(new Vector3(-roadWidth, 0, waitingRadius), new Vector3(-roadWidth, 0, size));
            
            CreateWaysIn();
            
            waypoints.Add(wayOutEast.Key);
            waypoints.Add(wayOutEast.Value);
            waypoints.Add(wayOutSouth.Key);
            waypoints.Add(wayOutSouth.Value);
            waypoints.Add(wayOutWest.Key);
            waypoints.Add(wayOutWest.Value);
            waypoints.Add(wayOutNorth.Key);
            waypoints.Add(wayOutNorth.Value);
        }

        /// <summary>
        /// Generates the roundabout waypoints.
        /// </summary>
        private void GenerateRoundaboutWaypoints()
        {
            Waypoint previous = null;
            for (int i = 0; i < roundaboutSteps; i++)
            {
                float circumferenceProgress = (float)i / roundaboutSteps;
                float currentRadius = circumferenceProgress * 2 * Mathf.PI;
            
                float x = Mathf.Cos(currentRadius) * roundaboutRadius;
                float z = Mathf.Sin(currentRadius) * roundaboutRadius;
                
                var newWaypoint = CreateNewWaypoint(new Vector3(x, 0, z), i + 1, WaypointType.Continue, previous);
                previous = newWaypoint;
                waypoints.Add(newWaypoint);
            }
            waypoints[0].Configure(WaypointType.Continue, waypoints[^1]);
        }

        /// <summary>
        /// Creates a new waypoint at the given position.
        /// </summary>
        private Waypoint CreateNewWaypoint(Vector3 position, int value, WaypointType type, Waypoint nextWaypoint)
        {
            GameObject newSpawnLocation = new GameObject($"{type} Waypoint {value}");
            Waypoint waypoint = newSpawnLocation.AddComponent<Waypoint>();
            waypoint.Configure(type, nextWaypoint);
            EditorUtility.SetDirty(waypoint);
            newSpawnLocation.transform.SetParent(waypointsParent);
            newSpawnLocation.transform.localPosition = position;
            return waypoint;
        }

        /// <summary>
        /// Creates a waypoint at the given position with the closest waypoint as the next waypoint.
        /// </summary>
        private Waypoint CreateNewWaypoint(Vector3 position, int value, WaypointType type)
        {
            Waypoint closestWaypoint = GetClosestWaypoint(position);
            return CreateNewWaypoint(position, value, type, closestWaypoint);
        }

        private Waypoint GetClosestWaypoint(Vector3 position)
        {
            float currentDistance = float.MaxValue;
            Waypoint closestWaypoint = null;
            foreach (var waypoint in waypoints)
            {
                if (Vector3.Distance(waypoint.transform.position, position) < currentDistance)
                {
                    currentDistance = Vector3.Distance(waypoint.transform.position, position);
                    closestWaypoint = waypoint;
                }
            }
            return closestWaypoint;
        }
        
        private Waypoint GetClosestWaypointOfType(Vector3 position, WaypointType type)
        {
            float currentDistance = float.MaxValue;
            Waypoint closestWaypoint = null;
            foreach (var waypoint in waypoints)
            {
                if (waypoint.Type != type) continue;
                
                if (Vector3.Distance(waypoint.transform.position, position) < currentDistance)
                {
                    currentDistance = Vector3.Distance(waypoint.transform.position, position);
                    closestWaypoint = waypoint;
                }
            }
            return closestWaypoint;
        }
        
        /// <summary>
        /// Creates a way out from the spinner. Grabs the closest part of the circle and takes the next waypoint. so the
        /// trucks don't do a full 90 degrees turn and rather turn out "naturally".
        /// </summary>
        /// <param name="wayOutPosition">A waypoint just out of the turn</param>
        /// <param name="despawnPosition">The last waypoint that despawns</param>
        /// <returns></returns>
        private KeyValuePair<Waypoint, Waypoint> CreateWayOut(Vector3 wayOutPosition, Vector3 despawnPosition)
        {
            Waypoint despawnWaypoint = CreateNewWaypoint(despawnPosition, 1, WaypointType.Despawn, null);
            Waypoint wayOutWaypoint = CreateNewWaypoint(wayOutPosition, 1, WaypointType.Continue, despawnWaypoint);
            Waypoint closestToWayOutWaypointEast = GetClosestWaypointOfType(wayOutPosition, WaypointType.Continue);
            int index = waypoints.IndexOf(closestToWayOutWaypointEast);
            int nextIndex = index + 1;
            if (nextIndex > waypoints.Count - 1) 
                nextIndex = 0;
            Waypoint next = waypoints[nextIndex];
            next.Configure(WaypointType.Decision, next.GetNextWaypoint(), wayOutWaypoint);
            return new KeyValuePair<Waypoint, Waypoint>(despawnWaypoint, wayOutWaypoint);
        }
#endif
    }
}
