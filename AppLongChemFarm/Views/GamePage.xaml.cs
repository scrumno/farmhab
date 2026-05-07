using System.ComponentModel;
using AppLongChemFarm.ViewModels;

namespace AppLongChemFarm.Views
{
    public partial class GamePage : ContentPage
    {
        private readonly GameViewModel _vm;

        public GamePage(GameViewModel vm)
        {
            InitializeComponent();
            BindingContext = _vm = vm;

            // Прячем нав-бар Shell во время игры — погружаемся в игровой режим.
            _vm.PropertyChanged += OnVmPropertyChanged;
            ApplyImmersiveState();
        }

        private void OnVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(GameViewModel.IsRunning))
                ApplyImmersiveState();
        }

        private void ApplyImmersiveState()
        {
            Shell.SetNavBarIsVisible(this, !_vm.IsRunning);
            Shell.SetTabBarIsVisible(this, !_vm.IsRunning);
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            ApplyImmersiveState();
            if (_vm.AppearingCommand.CanExecute(null))
                _vm.AppearingCommand.Execute(null);
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            // Возвращаем нав-бар, если игрок ушёл из вкладки «Антистресс».
            Shell.SetNavBarIsVisible(this, true);
            Shell.SetTabBarIsVisible(this, true);

            if (_vm.IsRunning && _vm.StopCommand.CanExecute(null))
                _vm.StopCommand.Execute(null);
        }

        private void OnFieldTapped(object? sender, TappedEventArgs e)
        {
            var pos = e.GetPosition(GameField);
            if (pos is null) return;
            _vm.TryHitPill(pos.Value.X, pos.Value.Y);
        }

        private void OnFieldSizeChanged(object? sender, EventArgs e)
        {
            if (sender is VisualElement v)
            {
                _vm.FieldWidth  = v.Width;
                _vm.FieldHeight = v.Height;
            }
        }
    }
}
