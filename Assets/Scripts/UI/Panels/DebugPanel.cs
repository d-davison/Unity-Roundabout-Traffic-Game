using UnityEngine;

namespace UI.Panels
{
    public class DebugPanel : BasePanel
    {
        public void SetTimeScale(float timeScale)
        {
            Time.timeScale = timeScale;
        }
    }
}
