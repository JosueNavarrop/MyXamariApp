using System.Collections.ObjectModel;
using System.Threading.Tasks;
using MyXamariApp.Models;
using MyXamariApp.Services;
using Xamarin.Forms;

namespace MyXamariApp.ViewModels
{
    /// <summary>
    /// Pantalla de clima. Por ahora muestra datos de ejemplo;
    /// en el Feature 3 se conecta a la API de Open-Meteo.
    /// </summary>
    public class WeatherViewModel : BaseViewModel
    {
        private readonly ICityRepository repository = DependencyService.Get<ICityRepository>();

        public ObservableCollection<City> Cities { get; } = new ObservableCollection<City>();

        private City selectedCity;
        public City SelectedCity { get => selectedCity; set => SetProperty(ref selectedCity, value); }

        private bool hasResult;
        public bool HasResult { get => hasResult; set => SetProperty(ref hasResult, value); }

        private string resultCity;
        public string ResultCity { get => resultCity; set => SetProperty(ref resultCity, value); }

        private string temperature;
        public string Temperature { get => temperature; set => SetProperty(ref temperature, value); }

        private string description;
        public string Description { get => description; set => SetProperty(ref description, value); }

        private string humidity;
        public string Humidity { get => humidity; set => SetProperty(ref humidity, value); }

        private string wind;
        public string Wind { get => wind; set => SetProperty(ref wind, value); }

        public Command ConsultCommand { get; }

        public WeatherViewModel()
        {
            Title = "Clima";
            ConsultCommand = new Command(async () => await ConsultAsync());
        }

        public async Task LoadCitiesAsync()
        {
            var previous = SelectedCity?.Id;
            var list = await repository.GetAllAsync();
            Cities.Clear();
            foreach (var city in list)
                Cities.Add(city);

            SelectedCity = null;
            foreach (var city in Cities)
                if (city.Id == previous)
                    SelectedCity = city;
        }

        private async Task ConsultAsync()
        {
            if (SelectedCity == null)
            {
                await Shell.Current.DisplayAlert("Elige una ciudad", "Selecciona una ciudad de la lista.", "OK");
                return;
            }

            // Datos de ejemplo (Feature 1). Se reemplazan por la API en el Feature 3.
            ResultCity = $"{SelectedCity.Name}, {SelectedCity.Country}";
            Temperature = "24 °C";
            Description = "Parcialmente nublado";
            Humidity = "65 %";
            Wind = "12 km/h";
            HasResult = true;
        }
    }
}
