using System.Collections.ObjectModel;
using System.Threading.Tasks;
using MyXamariApp.Models;
using MyXamariApp.Services;
using MyXamariApp.Views;
using Xamarin.Forms;

namespace MyXamariApp.ViewModels
{
    public class CitiesViewModel : BaseViewModel
    {
        private readonly ICityRepository repository = DependencyService.Get<ICityRepository>();

        public ObservableCollection<City> Cities { get; } = new ObservableCollection<City>();

        public Command LoadCommand { get; }
        public Command AddCommand { get; }
        public Command<City> EditCommand { get; }
        public Command<City> DeleteCommand { get; }

        public CitiesViewModel()
        {
            Title = "Mis ciudades";
            LoadCommand = new Command(async () => await LoadAsync());
            AddCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(CityEditPage)));
            EditCommand = new Command<City>(async city => await Shell.Current.GoToAsync($"{nameof(CityEditPage)}?id={city.Id}"));
            DeleteCommand = new Command<City>(async city => await DeleteAsync(city));
        }

        public async Task LoadAsync()
        {
            IsBusy = true;
            try
            {
                var list = await repository.GetAllAsync();
                Cities.Clear();
                foreach (var city in list)
                    Cities.Add(city);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task DeleteAsync(City city)
        {
            if (city == null)
                return;

            bool confirm = await Shell.Current.DisplayAlert(
                "Borrar ciudad", $"¿Seguro que quieres borrar {city.Name}?", "Borrar", "Cancelar");
            if (!confirm)
                return;

            await repository.DeleteAsync(city);
            Cities.Remove(city);
        }
    }
}
