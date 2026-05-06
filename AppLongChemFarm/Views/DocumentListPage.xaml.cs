using AppLongChemFarm.ViewModels;

namespace AppLongChemFarm.Views
{
    public partial class DocumentListPage : ContentPage
    {
        private readonly DocumentListViewModel _vm;

        public DocumentListPage(DocumentListViewModel vm)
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
