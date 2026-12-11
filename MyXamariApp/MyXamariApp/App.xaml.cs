using MyXamariApp.Services;
using Xamarin.Forms;

namespace MyXamariApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Una sola instancia de la base de datos para toda la app
            DependencyService.RegisterSingleton(new CityDatabase());

            MainPage = new AppShell();
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
