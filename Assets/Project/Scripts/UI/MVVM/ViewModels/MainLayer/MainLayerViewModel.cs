using System;

namespace UI.MVVM.ViewModels.MainLayer
{
    public sealed class MainLayerViewModel : IDisposable
    {
        public void RequestExit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void Dispose()
        {
        }
    }
}

