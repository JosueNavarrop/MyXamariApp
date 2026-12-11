using System;
using SQLite;

namespace MyXamariApp.Models
{
    /// <summary>
    /// Representa una fila de la tabla "Ciudades" en la base de datos SQLite.
    /// Cada propiedad es una columna.
    /// </summary>
    [Table("Ciudades")]
    public class City
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(100)]
        public string Country { get; set; }

        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
