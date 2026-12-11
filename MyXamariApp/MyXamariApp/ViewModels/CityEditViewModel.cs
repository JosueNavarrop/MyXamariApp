using System.Globalization;
using System.Threading.Tasks;
using MyXamariApp.Models;
using MyXamariApp.Services;
using Xamarin.Forms;

namespace MyXamariApp.ViewModels
{
    /// <summary>
    /// Formulario para agregar una ciudad nueva o editar una existente.
    /// </summary>
    public class CityEditViewModel : BaseViewModel
    {
        private readonly ICityRepository repository = DependencyService.Get<ICityRepository>();

        private int id;

        private string name;
        public string Name { get => name; set => SetProperty(ref name, value); }

        private string country;
        public string Country { get => country; set => SetProperty(ref country, value); }

        // Se manejan como texto para que el usuario pueda escribir "-" o "." sin problemas
        private string latitude;
        public string Latitude { get => latitude; set => SetProperty(ref latitude, value); }

        private string longitude;
        public string Longitude { get => longitude; set => SetProperty(ref longitude, value); }

        private string notes;
        public string Notes { get => notes; set => SetProperty(ref notes, value); }

        public Command SaveCommand { get; }
        public Command CancelCommand { get; }

        public CityEditViewModel()
        {
            Title = "Nueva ciudad";
            SaveCommand = new Command(async () => await SaveAsync());
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        public async Task LoadAsync(int cityId)
        {
            var city = await repository.GetAsync(cityId);
            if (city == null)
                return;

            id = city.Id;
            Name = city.Name;
            Country = city.Country;
            Latitude = city.Latitude.ToString(CultureInfo.InvariantCulture);
            Longitude = city.Longitude.ToString(CultureInfo.InvariantCulture);
            Notes = city.Notes;
            Title = "Editar ciudad";
        }

        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                await Shell.Current.DisplayAlert("Falta información", "Escribe el nombre de la ciudad.", "OK");
                return;
            }

            if (!TryParseCoordinate(Latitude, -90, 90, out double lat) ||
                !TryParseCoordinate(Longitude, -180, 180, out double lon))
            {
                await Shell.Current.DisplayAlert("Coordenadas no válidas",
                    "La latitud debe estar entre -90 y 90, y la longitud entre -180 y 180.", "OK");
                return;
            }

            await repository.SaveAsync(new City
            {
                Id = id,
                Name = Name.Trim(),
                Country = Country?.Trim(),
                Latitude = lat,
                Longitude = lon,
                Notes = Notes?.Trim()
            });

            await Shell.Current.GoToAsync("..");
        }

        // Acepta punto o coma como separador decimal
        private static bool TryParseCoordinate(string text, double min, double max, out double value) =>
            double.TryParse((text ?? string.Empty).Trim().Replace(',', '.'),
                            NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            && value >= min && value <= max;
    }
}
