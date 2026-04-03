using Money;
using UnityEngine;

namespace Managers
{
    public class SceneManager : MonoBehaviour
    {
        #region Singleton
        public static SceneManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }
        #endregion
        
        [Header("Scene References")]
        [SerializeField] private AgentManager _agentManager;
        public AgentManager AgentManager => _agentManager;
        
        [SerializeField] private Spinner.SpinnerController spinnerController;
        public Spinner.SpinnerController SpinnerController => spinnerController;
        
        [SerializeField] private GameManager _gameManager;
        public GameManager GameManager => _gameManager;
        
        [SerializeField] private UIManager _uiManager;
        public UIManager UIManager => _uiManager;
        
        [SerializeField] private MoneySpawnController _moneySpawnController;
        public MoneySpawnController MoneySpawnController => _moneySpawnController;
    }
}
