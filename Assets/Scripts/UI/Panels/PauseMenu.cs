using Managers;

namespace UI.Panels
{
    public class PauseMenu : BasePanel
    {
        public void ResumeGame()
        {
            SceneManager.Instance.GameManager.ResumeGame();
        }
    }
}
