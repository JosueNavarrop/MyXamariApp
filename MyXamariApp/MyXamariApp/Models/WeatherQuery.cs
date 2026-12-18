using System;
using SQLite;

namespace MyXamariApp.Models
{
    /// <summary>
    /// Fila de la tabla "Consultas": cada vez que se consulta el clima se guarda una.
    /// CityId es una llave foránea que apunta a Ciudades.Id (relación uno a muchos:
    /// una ciudad tiene muchas consultas). La tabla se crea con SQL en CityDatabase.
    /// </summary>
    [Table("Consultas")]
    public class WeatherQuery
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int CityId { get; set; }

        public string Location { get; set; }
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public int Humidity { get; set; }
        public double WindSpeed { get; set; }
        public int WeatherCode { get; set; }
        public string Description { get; set; }

        // Pronóstico de los próximos días en formato JSON, para mostrarlo sin Internet
        public string ForecastJson { get; set; }

        public DateTime QueriedAt { get; set; }
    }
}
