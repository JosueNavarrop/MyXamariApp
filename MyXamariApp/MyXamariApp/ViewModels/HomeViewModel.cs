using Xamarin.Forms;

namespace MyXamariApp.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        public Command<string> NavigateCommand { get; }

        public HomeViewModel()
        {
            Title = "Inicio";
            // Cambia a la pestaña indicada, por ejemplo "//ciudades"
            NavigateCommand = new Command<string>(async route => await Shell.Current.GoToAsync(route));
        }
    }
}
