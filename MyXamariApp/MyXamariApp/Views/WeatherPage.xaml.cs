using MyXamariApp.ViewModels;
using Xamarin.Forms;

namespace MyXamariApp.Views
{
    public partial class WeatherPage : ContentPage
    {
        private readonly WeatherViewModel viewModel;

        public WeatherPage()
        {
            InitializeComponent();
            BindingContext = viewModel = new WeatherViewModel();
        }

        // Recarga las ciudades por si se agregó o borró alguna en la pestaña Ciudades
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await viewModel.LoadCitiesAsync();
        }
    }
}
