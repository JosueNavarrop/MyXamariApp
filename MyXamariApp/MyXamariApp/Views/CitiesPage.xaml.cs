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

        // Recarga la lista cada vez que se vuelve a esta pantalla (por ejemplo, después de editar)
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await viewModel.LoadAsync();
        }
    }
}
