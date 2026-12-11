using MyXamariApp.ViewModels;
using Xamarin.Forms;

namespace MyXamariApp.Views
{
    public partial class CitiesPage : ContentPage
    {
        private readonly CitiesViewModel viewModel;

        public CitiesPage()
        {
            InitializeComponent();
            BindingContext = viewModel = new CitiesViewModel();
        }

        // Vuelve a leer la tabla cada vez que se muestra la pantalla (por ejemplo, después de guardar)
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await viewModel.LoadAsync();
        }
    }
}
