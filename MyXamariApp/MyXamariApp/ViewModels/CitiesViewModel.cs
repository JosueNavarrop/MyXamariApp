using System.Collections.ObjectModel;
using System.Threading.Tasks;
using MyXamariApp.Models;
using MyXamariApp.Services;
using MyXamariApp.Views;
using Xamarin.Forms;

namespace MyXamariApp.ViewModels
{
    /// <summary>
    /// Lista de ciudades leída desde la tabla "Ciudades" de SQLite.
    /// </summary>
    public class CitiesViewModel : BaseViewModel
    {
        private readonly CityDatabase database = DependencyService.Get<CityDatabase>();

        public ObservableCollection<City> Cities { get; } = new ObservableCollection<City>();

        private string summary;
        public string Summary { get => summary; set => SetProperty(ref summary, value); }

        public Command LoadCommand { get; }
        public Command AddCommand { get; }
        public Command<City> EditCommand { get; }
        public Command<City> DeleteCommand { get; }

        public CitiesViewModel()
        {
            Title = "Ciudades";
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
                var list = await database.GetAllAsync();
                Cities.Clear();
                foreach (var city in list)
                    Cities.Add(city);
                UpdateSummary();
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
                "Borrar ciudad", $"¿Seguro que quieres borrar {city.Name}? También se borrará su historial de consultas.", "Borrar", "Cancelar");
            if (!confirm)
                return;

            await database.DeleteAsync(city);
            Cities.Remove(city);
            UpdateSummary();
        }

        private void UpdateSummary() =>
            Summary = Cities.Count == 1
                ? "1 registro en la tabla Ciudades"
                : $"{Cities.Count} registros en la tabla Ciudades";
    }
}
