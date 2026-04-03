using System;
using System.Collections.Generic;
using System.Linq;
using Components;
using DG.Tweening;
using Managers;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

namespace Agents
{
    /// <summary>
    /// Base class for all agents
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(Collider))]
    public class AgentBase : MonoBehaviour
    {
        [Header("Base Agent Configuration")]
        [SerializeField] protected NavMeshAgent navMeshAgent;
        [SerializeField] protected GameObject targetRotationArrow;
        [SerializeField] protected AgentType agentType;
        [SerializeField] protected ObstacleAvoidanceType obstacleAvoidanceType;
        [SerializeField] [Range(1, 50)] protected float rotationSpeed = 10f;
        [SerializeField] private bool canTurnWhileStill = false;
        [SerializeField] private ParticleSystem bumpParticleSystem;
        [SerializeField] private GameObject destinationMarker;
        
        
        [Header("Invulnerability Configuration")]
        [SerializeField] [Range(1, 5)] private float invulnerableTimeAfterBump = 4f;
        [SerializeField] [Range(1, 5)] private float bumpAnimationLengthAfterBump = 2f;
        [SerializeField] [Range(0.1f, 5)] private float invulnerabilityPulseSpeed = 4f;
        [SerializeField] private Color baseColor = Color.white;
        [SerializeField] private Color invulnerablePulseColor = Color.red;
        
        [Header("Scale Pulser")]
        [SerializeField] private ScalePulserSettings scalePulserSettings;
        
        public AgentType AgentType => agentType;
        public int Id => _id;
        public Color Color => _color;

        private int _id;
        private bool _pulseUp = true;
        private float _invulnerableTimer = -1;
        private float _bumpTimer = -1;
        private float _pulseTimer = -1;
        private Color _color;
        private GameObject _graphics;
        private MeshRenderer[] _renderers;
        private Collider _collider;
        private ScalePulser _scalePulser;

        private static readonly float BumpDistance = 1f;
        protected static readonly float AgentStoppingDistance = 0.6f;

        protected virtual void Awake()
        {
            if (navMeshAgent == null)
            {
                navMeshAgent = GetComponent<NavMeshAgent>();
            }
            
            _collider = GetComponent<Collider>();
            
            navMeshAgent.updatePosition = false;
            navMeshAgent.updateRotation = false;
            navMeshAgent.autoBraking = false; 
            navMeshAgent.stoppingDistance = AgentStoppingDistance;
            navMeshAgent.obstacleAvoidanceType = obstacleAvoidanceType;
        }

        protected virtual void Update()
        {
            UpdateInvulnerability();
            UpdateBumpTimer();
            
            bool moved = DriveTowardsTarget();
            if (moved || canTurnWhileStill) RotateTowardsTarget();
            
            UpdateDestinationMarker();
        }

        private void OnEnable()
        {
            ReEnableDriving();
        }

        public void ConfigureAgent(int id, AgentGraphicsType graphicsType)
        {
            _id = id;
            _color = AgentColors.GetColor(graphicsType);
            AddressablesManager.Instance.LoadAsset<GameObject>(graphicsType.ToString(), OnGraphicsLoaded);
        }

        public virtual void SpawnAgent(Vector3 position)
        {
            gameObject.SetActive(true);
            navMeshAgent.Warp(position);
            transform.position = position;

            // Make the agent face the middle.
            transform.LookAt(new Vector3(0, transform.position.y, 0));

            if (navMeshAgent != null && navMeshAgent.isOnNavMesh)
            {
                navMeshAgent.Warp(position);
                navMeshAgent.ResetPath();
                navMeshAgent.nextPosition = position;
            }
        }

        public virtual void DespawnAgent()
        {
            gameObject.SetActive(false);
        }

        /// <summary>
        /// Bumps the agent away from the bumping agent and applies an invulnerability.
        /// </summary>
        /// <param name="bumpingAgent">The agent that has bumped this one</param>
        /// <returns>Whether a bump can be applied</returns>
        public bool BumpAgent(AgentBase bumpingAgent)
        {
            if (_invulnerableTimer >= 0)
            {
                return false; // Currently invulnerable.
            }
            
            BumpAway(bumpingAgent);
            MakeInvulnerable();
            PlayBumpParticle(bumpingAgent);
            _scalePulser.Disable();
            return true;
        }

        protected virtual void ReEnableDriving()
        {
            _bumpTimer = -1;
            navMeshAgent.Warp(transform.position);
            
            if (_scalePulser)
                _scalePulser.Enable();
        }

        private bool CanDrive()
        {
            if (_bumpTimer > 0)
            {
                return false; //Currently bumped, don't move
            }
            return true;
        }

        private void BumpAway(AgentBase bumpingAgent)
        {
            _bumpTimer = bumpAnimationLengthAfterBump;
            var bumpDirection =  transform.position - bumpingAgent.transform.position;
            var targetPosition = transform.position + bumpDirection.normalized * BumpDistance;
            gameObject.transform.DOMove(targetPosition, bumpAnimationLengthAfterBump);
        }

        private void MakeInvulnerable()
        {
            _invulnerableTimer = invulnerableTimeAfterBump;
        }

        private void PlayBumpParticle(AgentBase bumpingAgent)
        {
            if (bumpParticleSystem == null)
            {
                Debug.LogWarning("Bump particle system not set");
                return;
            }
            
            if (bumpParticleSystem.isPlaying)
                bumpParticleSystem.Stop();
            
            Vector3 middlePosition = (transform.position + bumpingAgent.transform.position) / 2;
            bumpParticleSystem.transform.position = middlePosition;
            bumpParticleSystem.Play();
        }

        private void UpdateInvulnerability()
        {
            if (_invulnerableTimer >= 0)
            {
                _invulnerableTimer -= Time.deltaTime;
                
                float change = invulnerabilityPulseSpeed * Time.deltaTime;
                if (!_pulseUp)
                    change *= -1;
                
                _pulseTimer += change;
                if (_pulseTimer >= 1 || _pulseTimer <= 0)
                {
                    _pulseUp = !_pulseUp;
                    _pulseTimer = Mathf.Clamp(_pulseTimer, 0.001f, 0.999f);
                }
                
                UpdatePulseColor();
                
                if (_invulnerableTimer <= 0)
                {
                    // Re-enable collider.
                    _invulnerableTimer = -1;
                    ChangeColour(_color);
                    _pulseTimer = 0;
                    _pulseUp = true;
                }
            }
        }

        private void UpdateBumpTimer()
        {
            if (_bumpTimer >= 0)
            {
                _bumpTimer -= Time.deltaTime;
                
                if (_bumpTimer < 0)
                {
                    ReEnableDriving();
                }
            }
        }

        private void UpdatePulseColor()
        {
            Color targetColor = Color.Lerp(_color, invulnerablePulseColor, _pulseTimer);
            ChangeColour(targetColor);
        }

        private void OnGraphicsLoaded(GameObject graphics, bool loadedSuccessfully)
        {
            if (!loadedSuccessfully)
            {
                Debug.LogError("Failed to load graphics for agent");
                return;
            }

            _graphics = Instantiate(graphics, transform);
            var renderers = _graphics.GetComponentsInChildren<MeshRenderer>().ToList();
            var final = new List<MeshRenderer>();
            foreach (var r in renderers)
            {
                if (r.name == "Tyre")
                    continue;
                final.Add(r);
            }
            _renderers = final.ToArray();
            ChangeColour(_color);
            _scalePulser = _graphics.AddComponent<ScalePulser>();
            _scalePulser.Configure(scalePulserSettings);
            _graphics.transform.localScale = Vector3.one * scalePulserSettings.defaultScale;
        }

        private void RotateTowardsTarget()
        {
            if (!CanDrive()) return;
            targetRotationArrow.transform.LookAt(navMeshAgent.destination);
            
            var targetYRotation = targetRotationArrow.transform.eulerAngles.y;
            var currentYRotation = transform.eulerAngles.y;
            
            var newYRotation = Mathf.LerpAngle(currentYRotation, targetYRotation, Time.deltaTime * rotationSpeed);
            
            transform.rotation = Quaternion.Euler(0, newYRotation, 0);
        }

        /// <summary>
        /// Moves the agent towards the destination.
        /// </summary>
        /// <returns>Whether we have applied movement this frame</returns>
        private bool DriveTowardsTarget()
        {
            if (!CanDrive()) return false;

            if (navMeshAgent.remainingDistance < navMeshAgent.stoppingDistance)
            {
                // We've reached our desintation (or just abouts)
                return false;
            }
            else
            {
                transform.position += transform.forward * navMeshAgent.speed * Time.deltaTime;
                return true;
            }
        }

        private void UpdateDestinationMarker()
        {
            if (destinationMarker == null) return;
            destinationMarker.transform.position = navMeshAgent.destination;
        }

        private void ChangeColour(Color color)
        {
            foreach (var r in _renderers)
                r.material.color = color;
        }
    }
}