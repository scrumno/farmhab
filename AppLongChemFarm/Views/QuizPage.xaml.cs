using AppLongChemFarm.ViewModels;

namespace AppLongChemFarm.Views
{
    public partial class QuizPage : ContentPage
    {
        public QuizPage(QuizPageViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}
