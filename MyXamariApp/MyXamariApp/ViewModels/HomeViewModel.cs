using Xamarin.Forms;

namespace MyXamariApp.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        private string name;
        public string Name { get => name; set => SetProperty(ref name, value); }

        private string greeting;
        public string Greeting { get => greeting; set => SetProperty(ref greeting, value); }

        public Command GreetCommand { get; }

        public HomeViewModel()
        {
            Title = "Inicio";
            GreetCommand = new Command(Greet);
        }

        private void Greet()
        {
            Greeting = string.IsNullOrWhiteSpace(Name)
                ? "Escribe tu nombre para saludarte."
                : $"¡Hola, {Name.Trim()}! Bienvenido a Mi Clima.";
        }
    }
}
