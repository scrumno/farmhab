using AppLongChemFarm.Views;

namespace AppLongChemFarm
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("pdfviewer", typeof(PdfViewerPage));
            Routing.RegisterRoute("quiz", typeof(QuizPage));
            Routing.RegisterRoute("result", typeof(QuizResultPage));
        }
    }
}
