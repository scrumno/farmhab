using AppLongChemFarm.ViewModels;

namespace AppLongChemFarm.Views
{
    public partial class QuizListPage : ContentPage
    {
        private readonly QuizListViewModel _vm;

        public QuizListPage(QuizListViewModel vm)
        {
            InitializeComponent();
            BindingContext = _vm = vm;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (_vm.AppearingCommand.CanExecute(null))
                _vm.AppearingCommand.Execute(null);
        }
    }
}
