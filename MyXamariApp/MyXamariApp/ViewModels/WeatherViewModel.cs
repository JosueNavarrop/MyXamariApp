using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using MyXamariApp.Models;
using MyXamariApp.Services;
using MyXamariApp.Views;
using Newtonsoft.Json;
using Xamarin.Essentials;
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

        private bool isOffline;
        public bool IsOffline { get => isOffline; set => SetProperty(ref isOffline, value); }

        private string offlineMessage;
        public string OfflineMessage { get => offlineMessage; set => SetProperty(ref offlineMessage, value); }

        public Command ConsultCommand { get; }
        public Command HistoryCommand { get; }

        public WeatherViewModel()
        {
            Title = "Clima";
            ConsultCommand = new Command(async () => await ConsultAsync(), () => !IsBusy);
            HistoryCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(HistoryPage)));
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

            var city = SelectedCity;
            IsBusy = true;
            try
            {
                // Sin conexión no tiene caso llamar a la API: se usa directamente SQLite
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    await ShowOfflineAsync(city);
                    return;
                }

                // 1) Buscar las coordenadas de la ciudad
                var place = await weatherService.FindCityAsync(city.Name, city.Country);
                if (place == null)
                {
                    HasResult = false;
                    await Shell.Current.DisplayAlert("Ciudad no encontrada",
                        $"La API no encontró \"{city.Name}\". Revisa que el nombre esté bien escrito.", "OK");
                    return;
                }

                // 2) Pedir el clima para esas coordenadas
                var forecast = await weatherService.GetForecastAsync(place.Latitude, place.Longitude);

                // 3) Guardar la consulta en la tabla Consultas (historial y modo sin Internet)
                var query = ToQuery(city, place, forecast);
                await database.SaveQueryAsync(query);

                ShowQuery(query, offline: false);
            }
            catch (Exception ex) when (IsNetworkError(ex))
            {
                // Se perdió la conexión durante la consulta
                await ShowOfflineAsync(city);
            }
            catch (Exception ex)
            {
                // Cualquier otro error se muestra en un mensaje en lugar de cerrar la app
                await Shell.Current.DisplayAlert("Error", $"No se pudo consultar el clima: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Sin Internet: se muestra la última consulta guardada en SQLite, si existe
        private async Task ShowOfflineAsync(City city)
        {
            var lastQuery = await database.GetLastQueryAsync(city.Id);
            if (lastQuery != null)
                ShowQuery(lastQuery, offline: true);
            else
                await ShowConnectionErrorAsync();
        }

        // En Android los errores de red pueden llegar como excepciones de Java
        // (por ejemplo java.net.UnknownHostException), no solo como HttpRequestException
        private static bool IsNetworkError(Exception ex)
        {
            for (var e = ex; e != null; e = e.InnerException)
            {
                if (e is HttpRequestException || e is TaskCanceledException ||
                    e is System.Net.WebException || e is System.IO.IOException)
                    return true;

                var name = e.GetType().Name;
                if (name.Contains("UnknownHost") || name.Contains("Socket") ||
                    name.Contains("Connect") || name.Contains("IOException"))
                    return true;
            }
            return false;
        }

        // Convierte la respuesta de la API en una fila de la tabla Consultas
        private static WeatherQuery ToQuery(City city, GeocodingResult place, ForecastResponse forecast)
        {
            var current = forecast.Current;
            var daily = forecast.Daily;

            var days = new List<ForecastDay>();
            for (int i = 0; i < daily.Dates.Count; i++)
            {
                days.Add(new ForecastDay
                {
                    Date = daily.Dates[i],
                    WeatherCode = daily.WeatherCodes[i],
                    Max = daily.MaxTemperatures[i],
                    Min = daily.MinTemperatures[i]
                });
            }

            return new WeatherQuery
            {
                CityId = city.Id,
                Location = string.IsNullOrWhiteSpace(place.Region) || place.Region == place.Name
                    ? $"{place.Name}, {place.Country}"
                    : $"{place.Name}, {place.Region}, {place.Country}",
                Temperature = current.Temperature,
                FeelsLike = current.FeelsLike,
                Humidity = current.Humidity,
                WindSpeed = current.WindSpeed,
                WeatherCode = current.WeatherCode,
                Description = WeatherService.Describe(current.WeatherCode).Description,
                ForecastJson = JsonConvert.SerializeObject(days),
                QueriedAt = DateTime.Now
            };
        }

        // Muestra en pantalla una consulta (recién hecha o guardada)
        private void ShowQuery(WeatherQuery query, bool offline)
        {
            var (description, icon) = WeatherService.Describe(query.WeatherCode);

            Location = query.Location;
            Icon = icon;
            Description = description;
            Temperature = $"{Math.Round(query.Temperature)} °C";
            FeelsLike = $"{Math.Round(query.FeelsLike)} °C";
            Humidity = $"{query.Humidity} %";
            Wind = $"{Math.Round(query.WindSpeed)} km/h";

            Forecast.Clear();
            var days = JsonConvert.DeserializeObject<List<ForecastDay>>(query.ForecastJson ?? "[]") ?? new List<ForecastDay>();
            string today = DateTime.Today.ToString("yyyy-MM-dd");
            foreach (var day in days)
            {
                var (dayDescription, dayIcon) = WeatherService.Describe(day.WeatherCode);
                Forecast.Add(new DailyForecast
                {
                    Day = day.Date == today ? "Hoy" : DayName(day.Date),
                    Icon = dayIcon,
                    Description = dayDescription,
                    Temperatures = $"{Math.Round(day.Max)}° / {Math.Round(day.Min)}°"
                });
            }

            IsOffline = offline;
            OfflineMessage = offline
                ? $"📴 Sin conexión. Mostrando el último clima guardado ({query.QueriedAt:dd/MM/yyyy HH:mm})."
                : string.Empty;
            HasResult = true;
        }

        // Día del pronóstico guardado dentro de ForecastJson
        private class ForecastDay
        {
            public string Date { get; set; }
            public int WeatherCode { get; set; }
            public double Max { get; set; }
            public double Min { get; set; }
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
