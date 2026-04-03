using Managers;
using Spinner;
using UnityEngine;

namespace Agents
{
    /// <summary>
    /// Playable agent that moves around and collects money
    /// </summary>
    public class AgentPlayable : AgentBase
    {
        [Header("Playable Agent Configuration")]
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private GameObject targetPositionArrow;
        
        private Camera _camera;
        private SpinnerController _spinnerController;

        protected override void Awake()
        {
            base.Awake();
            
            _camera = Camera.main;
        }

        private void Start()
        {
            _spinnerController = SceneManager.Instance.SpinnerController;
            targetPositionArrow.transform.SetParent(null);
        }

        protected override void Update()
        {
            UpdateTargetPosition();
            
            base.Update();
        }

        private void OnDestroy()
        {
            Destroy(targetPositionArrow);
        }

        protected override void ReEnableDriving()
        {
            base.ReEnableDriving();
        }

        private void UpdateTargetPosition()
        {
            var targetPosition = GetTargetPosition();
            if (!_spinnerController.IsInsideCircle(targetPosition))
            {
                targetPosition = _spinnerController.GetClosestPointOnCircumference(targetPosition);
            }
            
            navMeshAgent.SetDestination(targetPosition);
            targetPositionArrow.transform.position = targetPosition;
        }

        private Vector3 GetTargetPosition()
        {
            Ray ray = _camera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100, groundLayer))
            {
                return hit.point;
            }
            return transform.position;
        }
    }
}
