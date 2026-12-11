using MyXamariApp.Views;
using Xamarin.Forms;

namespace MyXamariApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Página que se abre encima de la pestaña Ciudades (no tiene pestaña propia)
            Routing.RegisterRoute(nameof(CityEditPage), typeof(CityEditPage));
        }
    }
}
