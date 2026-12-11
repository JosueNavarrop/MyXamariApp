using MyXamariApp.ViewModels;
using Xamarin.Forms;

namespace MyXamariApp.Views
{
    // Recibe el id de la ciudad por la ruta: CityEditPage?id=3 (sin id = ciudad nueva)
    [QueryProperty(nameof(CityId), "id")]
    public partial class CityEditPage : ContentPage
    {
        private readonly CityEditViewModel viewModel;

        public CityEditPage()
        {
            InitializeComponent();
            BindingContext = viewModel = new CityEditViewModel();
        }

        public string CityId
        {
            set
            {
                if (int.TryParse(value, out int id))
                    _ = viewModel.LoadAsync(id);
            }
        }
    }
}
