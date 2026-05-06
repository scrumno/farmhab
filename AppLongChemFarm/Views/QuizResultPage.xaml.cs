using AppLongChemFarm.ViewModels;

namespace AppLongChemFarm.Views
{
    public partial class QuizResultPage : ContentPage
    {
        public QuizResultPage(QuizResultViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}
