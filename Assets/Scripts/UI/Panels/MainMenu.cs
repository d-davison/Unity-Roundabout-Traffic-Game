using Managers;

namespace UI.Panels
{
    public class MainMenu : BasePanel
    {
        public void StartGame()
        {
            SceneManager.Instance.GameManager.StartGame();
        }
    }
}
