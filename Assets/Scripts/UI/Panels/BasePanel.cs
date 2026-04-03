using UnityEngine;

namespace UI.Panels
{
    public class BasePanel : MonoBehaviour
    {
        [Header("Panel Configuration")]
        [SerializeField] private PanelActions awakeAction = PanelActions.Hide;
        [SerializeField] private GameState gameState;
        [SerializeField] private GameObject panel;
        public GameState GameState => gameState;
        
        private bool _isOpen;
        
        private void Awake()
        {
            if (awakeAction == PanelActions.Show) Show();
            else Hide();
        }
        
        public virtual void Show()
        {
            panel.SetActive(true);
            _isOpen = true;
        }
        
        public virtual void Hide()
        {
            panel.SetActive(false);
            _isOpen = false;
        }
    }
}
