using System.Collections.Generic;
using Newtonsoft.Json;

namespace MyXamariApp.Models
{
    // Clases que representan el JSON que devuelve la API de Open-Meteo.
    // [JsonProperty] indica el nombre exacto del campo en el JSON.

    // ---- API de geocoding: https://geocoding-api.open-meteo.com/v1/search ----

    public class GeocodingResponse
    {
        [JsonProperty("results")]
        public List<GeocodingResult> Results { get; set; }
    }

    public class GeocodingResult
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("admin1")]
        public string Region { get; set; }

        [JsonProperty("latitude")]
        public double Latitude { get; set; }

        [JsonProperty("longitude")]
        public double Longitude { get; set; }
    }

    // ---- API de pronóstico: https://api.open-meteo.com/v1/forecast ----

    public class ForecastResponse
    {
        [JsonProperty("current")]
        public CurrentWeather Current { get; set; }

        [JsonProperty("daily")]
        public DailyWeather Daily { get; set; }
    }

    public class CurrentWeather
    {
        [JsonProperty("temperature_2m")]
        public double Temperature { get; set; }

        [JsonProperty("apparent_temperature")]
        public double FeelsLike { get; set; }

        [JsonProperty("relative_humidity_2m")]
        public int Humidity { get; set; }

        [JsonProperty("wind_speed_10m")]
        public double WindSpeed { get; set; }

        [JsonProperty("weather_code")]
        public int WeatherCode { get; set; }
    }

    public class DailyWeather
    {
        [JsonProperty("time")]
        public List<string> Dates { get; set; }

        [JsonProperty("weather_code")]
        public List<int> WeatherCodes { get; set; }

        [JsonProperty("temperature_2m_max")]
        public List<double> MaxTemperatures { get; set; }

        [JsonProperty("temperature_2m_min")]
        public List<double> MinTemperatures { get; set; }
    }
}
