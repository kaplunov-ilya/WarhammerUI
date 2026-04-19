using System;
using UI.MVVM.ViewModels.MainLayer;
using UI.Views.Contract;

namespace UI.MVVM.Binding
{
    public sealed class MainLayerBinder : IDisposable
    {
        private readonly IMainLayerView _view;
        private readonly MainLayerViewModel _vm;

        public MainLayerBinder(IMainLayerView view, MainLayerViewModel vm)
        {
            _view = view;
            _vm = vm;

            _view.OnExitClick += _vm.RequestExit;
        }

        public void Dispose()
        {
            _view.OnExitClick -= _vm.RequestExit;
        }
    }
}

