using UnityEngine;

namespace UI.Views
{
    public class BaseView : MonoBehaviour
    {
        public void SetActiveView(bool active)
        {
            gameObject.SetActive(active);
        }
    }
}