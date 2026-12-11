using System;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using MyXamariApp.Models;
using Newtonsoft.Json;

namespace MyXamariApp.Services
{
    /// <summary>
    /// Consume la API REST gratuita de Open-Meteo (no necesita registro ni clave).
    /// 1) Geocoding: convierte el nombre de una ciudad en coordenadas.
    /// 2) Forecast: devuelve el clima actual y el pronóstico para esas coordenadas.
    /// </summary>
    public class WeatherService
    {
        private const string GeocodingUrl = "https://geocoding-api.open-meteo.com/v1/search";
        private const string ForecastUrl = "https://api.open-meteo.com/v1/forecast";

        // Se usa un solo HttpClient para toda la app (recomendación de Microsoft)
        private static readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };

        /// <summary>
        /// GET /v1/search?name=...  Devuelve null si la ciudad no se encuentra.
        /// Si se indica el país, se prefiere el resultado de ese país.
        /// </summary>
        public async Task<GeocodingResult> FindCityAsync(string name, string country)
        {
            string url = $"{GeocodingUrl}?name={Uri.EscapeDataString(name)}&count=10&language=es&format=json";
            string json = await http.GetStringAsync(url);
            var response = JsonConvert.DeserializeObject<GeocodingResponse>(json);

            var results = response?.Results;
            if (results == null || results.Count == 0)
                return null;

            if (!string.IsNullOrWhiteSpace(country))
            {
                var sameCountry = results.FirstOrDefault(r => Normalize(r.Country) == Normalize(country));
                if (sameCountry != null)
                    return sameCountry;
            }

            return results[0];
        }

        /// <summary>
        /// GET /v1/forecast?latitude=...&amp;longitude=...  Clima actual y pronóstico de 5 días.
        /// </summary>
        public async Task<ForecastResponse> GetForecastAsync(double latitude, double longitude)
        {
            string url = string.Format(CultureInfo.InvariantCulture,
                "{0}?latitude={1}&longitude={2}" +
                "&current=temperature_2m,relative_humidity_2m,apparent_temperature,weather_code,wind_speed_10m" +
                "&daily=weather_code,temperature_2m_max,temperature_2m_min" +
                "&timezone=auto&forecast_days=5",
                ForecastUrl, latitude, longitude);

            string json = await http.GetStringAsync(url);
            return JsonConvert.DeserializeObject<ForecastResponse>(json);
        }

        /// <summary>
        /// Traduce el código del clima (estándar WMO) a un texto en español y un ícono.
        /// </summary>
        public static (string Description, string Icon) Describe(int code)
        {
            switch (code)
            {
                case 0: return ("Despejado", "☀️");
                case 1: return ("Mayormente despejado", "🌤️");
                case 2: return ("Parcialmente nublado", "⛅");
                case 3: return ("Nublado", "☁️");
                case 45:
                case 48: return ("Niebla", "🌫️");
                case 51:
                case 53:
                case 55: return ("Llovizna", "🌦️");
                case 56:
                case 57: return ("Llovizna helada", "🌧️");
                case 61:
                case 63:
                case 65: return ("Lluvia", "🌧️");
                case 66:
                case 67: return ("Lluvia helada", "🌧️");
                case 71:
                case 73:
                case 75:
                case 77: return ("Nieve", "❄️");
                case 80:
                case 81:
                case 82: return ("Chubascos", "🌦️");
                case 85:
                case 86: return ("Chubascos de nieve", "🌨️");
                case 95: return ("Tormenta", "⛈️");
                case 96:
                case 99: return ("Tormenta con granizo", "⛈️");
                default: return ("Desconocido", "❔");
            }
        }

        // Compara textos sin importar mayúsculas ni acentos ("México" == "mexico")
        private static string Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var builder = new StringBuilder();
            foreach (char c in text.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD))
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    builder.Append(c);
            return builder.ToString();
        }
    }
}
