using System.Collections.Generic;
using UI.Panels;
using UnityEngine;

namespace Managers
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private MainMenu mainMenu;
        [SerializeField] private HUD hud;
        [SerializeField] private PauseMenu pauseMenu;
        [SerializeField] private TextDisplayPanel textDisplayPanel;
        [SerializeField] private EndGamePanel endGamePanel;
        public TextDisplayPanel TextDisplayPanel => textDisplayPanel;
        
        private readonly Stack<BasePanel> _panelStack = new Stack<BasePanel>();

        private void Start()
        {
            PushPanel(mainMenu);
        }

        public void StartGame()
        {
            PopAll();
            PushPanel(hud);
        }

        public void PauseGame()
        {
            PushPanel(pauseMenu);
        }
        
        public void ResumeGame()
        {
            PopPanel();
        }

        public void EndGame()
        {
            PopAll();
            PushPanel(endGamePanel);
        }
        
        private void PushPanel(BasePanel panel)
        {
            _panelStack.Push(panel);
            panel.Show();
        }

        private void PopPanel()
        {
            BasePanel panel = _panelStack.Pop();
            panel.Hide();
        }
        
        private void PopAll()
        {
            while (_panelStack.Count > 0)
            {
                PopPanel();
            }
        }
    }
}
