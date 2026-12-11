namespace MyXamariApp.Models
{
    /// <summary>
    /// Ciudad guardada por el usuario. En el Feature 2 será la tabla de SQLite.
    /// </summary>
    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Notes { get; set; }

        // Texto listo para mostrar en pantalla (no se guarda)
        public string Coordinates => $"{Latitude:F2}, {Longitude:F2}";
    }
}
