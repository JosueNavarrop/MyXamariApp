namespace MyXamariApp.Models
{
    /// <summary>
    /// Un día del pronóstico, ya listo para mostrar en pantalla.
    /// </summary>
    public class DailyForecast
    {
        public string Day { get; set; }
        public string Icon { get; set; }
        public string Description { get; set; }
        public string Temperatures { get; set; }
    }
}
