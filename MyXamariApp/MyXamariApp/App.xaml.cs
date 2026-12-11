using MyXamariApp.Services;
using Xamarin.Forms;

namespace MyXamariApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Repositorio de ciudades. En el Feature 2 se cambia por la versión con SQLite.
            DependencyService.RegisterSingleton<ICityRepository>(new InMemoryCityRepository());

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
