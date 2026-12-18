using System;
using MyXamariApp.Services;

namespace MyXamariApp.Models
{
    /// <summary>
    /// Resultado del SELECT con JOIN entre Consultas y Ciudades (no es una tabla).
    /// </summary>
    public class HistoryItem
    {
        public int Id { get; set; }
        public int CityId { get; set; }
        public string CityName { get; set; }
        public string Country { get; set; }
        public double Temperature { get; set; }
        public int Humidity { get; set; }
        public double WindSpeed { get; set; }
        public int WeatherCode { get; set; }
        public string Description { get; set; }
        public DateTime QueriedAt { get; set; }

        public string Icon => WeatherService.Describe(WeatherCode).Icon;
        public string TemperatureText => $"{Math.Round(Temperature)} °C";
        public string Details => $"💧 {Humidity} %   🌬️ {Math.Round(WindSpeed)} km/h";
    }

    /// <summary>
    /// Resultado del SELECT con COUNT, AVG, MAX y MIN sobre la tabla Consultas.
    /// </summary>
    public class HistoryStats
    {
        public int Total { get; set; }
        public double? Average { get; set; }
        public double? Maximum { get; set; }
        public double? Minimum { get; set; }
    }

    /// <summary>
    /// Opción del filtro de la pantalla Historial ("Todas las ciudades" tiene Id 0).
    /// </summary>
    public class CityFilter
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
