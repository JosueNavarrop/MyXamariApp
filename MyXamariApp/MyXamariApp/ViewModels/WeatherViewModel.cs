using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using MyXamariApp.Models;
using MyXamariApp.Services;
using Xamarin.Forms;

namespace MyXamariApp.ViewModels
{
    /// <summary>
    /// Consulta el clima de una ciudad guardada en SQLite usando la API de Open-Meteo.
    /// </summary>
    public class WeatherViewModel : BaseViewModel
    {
        private static readonly CultureInfo Spanish = new CultureInfo("es-ES");

        private readonly CityDatabase database = DependencyService.Get<CityDatabase>();
        private readonly WeatherService weatherService = new WeatherService();

        public ObservableCollection<City> Cities { get; } = new ObservableCollection<City>();
        public ObservableCollection<DailyForecast> Forecast { get; } = new ObservableCollection<DailyForecast>();

        private City selectedCity;
        public City SelectedCity { get => selectedCity; set => SetProperty(ref selectedCity, value); }

        private bool hasResult;
        public bool HasResult { get => hasResult; set => SetProperty(ref hasResult, value); }

        private string location;
        public string Location { get => location; set => SetProperty(ref location, value); }

        private string icon;
        public string Icon { get => icon; set => SetProperty(ref icon, value); }

        private string temperature;
        public string Temperature { get => temperature; set => SetProperty(ref temperature, value); }

        private string description;
        public string Description { get => description; set => SetProperty(ref description, value); }

        private string feelsLike;
        public string FeelsLike { get => feelsLike; set => SetProperty(ref feelsLike, value); }

        private string humidity;
        public string Humidity { get => humidity; set => SetProperty(ref humidity, value); }

        private string wind;
        public string Wind { get => wind; set => SetProperty(ref wind, value); }

        public Command ConsultCommand { get; }

        public WeatherViewModel()
        {
            Title = "Clima";
            ConsultCommand = new Command(async () => await ConsultAsync(), () => !IsBusy);
            PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(IsBusy))
                    ConsultCommand.ChangeCanExecute();
            };
        }

        // Lee las ciudades de la tabla para llenar la lista desplegable
        public async Task LoadCitiesAsync()
        {
            int? previousId = SelectedCity?.Id;
            var list = await database.GetAllAsync();

            Cities.Clear();
            foreach (var city in list)
                Cities.Add(city);

            SelectedCity = null;
            foreach (var city in Cities)
                if (city.Id == previousId)
                    SelectedCity = city;
        }

        private async Task ConsultAsync()
        {
            if (SelectedCity == null)
            {
                await Shell.Current.DisplayAlert("Elige una ciudad", "Selecciona una ciudad de la lista.", "OK");
                return;
            }

            IsBusy = true;
            try
            {
                // 1) Buscar las coordenadas de la ciudad
                var place = await weatherService.FindCityAsync(SelectedCity.Name, SelectedCity.Country);
                if (place == null)
                {
                    HasResult = false;
                    await Shell.Current.DisplayAlert("Ciudad no encontrada",
                        $"La API no encontró \"{SelectedCity.Name}\". Revisa que el nombre esté bien escrito.", "OK");
                    return;
                }

                // 2) Pedir el clima para esas coordenadas
                var forecast = await weatherService.GetForecastAsync(place.Latitude, place.Longitude);
                ShowResult(place, forecast);
            }
            catch (HttpRequestException)
            {
                await ShowConnectionErrorAsync();
            }
            catch (TaskCanceledException)
            {
                await ShowConnectionErrorAsync();
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void ShowResult(GeocodingResult place, ForecastResponse forecast)
        {
            var current = forecast.Current;
            var (currentDescription, currentIcon) = WeatherService.Describe(current.WeatherCode);

            Location = string.IsNullOrWhiteSpace(place.Region) || place.Region == place.Name
                ? $"{place.Name}, {place.Country}"
                : $"{place.Name}, {place.Region}, {place.Country}";
            Icon = currentIcon;
            Description = currentDescription;
            Temperature = $"{Math.Round(current.Temperature)} °C";
            FeelsLike = $"{Math.Round(current.FeelsLike)} °C";
            Humidity = $"{current.Humidity} %";
            Wind = $"{Math.Round(current.WindSpeed)} km/h";

            Forecast.Clear();
            var daily = forecast.Daily;
            for (int i = 0; i < daily.Dates.Count; i++)
            {
                var (dayDescription, dayIcon) = WeatherService.Describe(daily.WeatherCodes[i]);
                Forecast.Add(new DailyForecast
                {
                    Day = i == 0 ? "Hoy" : DayName(daily.Dates[i]),
                    Icon = dayIcon,
                    Description = dayDescription,
                    Temperatures = $"{Math.Round(daily.MaxTemperatures[i])}° / {Math.Round(daily.MinTemperatures[i])}°"
                });
            }

            HasResult = true;
        }

        // "2026-12-12" -> "Sábado"
        private static string DayName(string isoDate)
        {
            var date = DateTime.ParseExact(isoDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            string name = Spanish.DateTimeFormat.GetDayName(date.DayOfWeek);
            return char.ToUpper(name[0]) + name.Substring(1);
        }

        private static Task ShowConnectionErrorAsync() =>
            Shell.Current.DisplayAlert("Sin conexión",
                "No se pudo conectar con el servicio del clima. Revisa tu conexión a Internet e inténtalo de nuevo.", "OK");
    }
}
