using MyXamariApp.Views;
using Xamarin.Forms;

namespace MyXamariApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Páginas que se abren encima de una pestaña (no tienen pestaña propia)
            Routing.RegisterRoute(nameof(CityEditPage), typeof(CityEditPage));
            Routing.RegisterRoute(nameof(HistoryPage), typeof(HistoryPage));
        }
    }
}
