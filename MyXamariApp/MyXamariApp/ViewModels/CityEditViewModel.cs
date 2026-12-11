using System;
using System.Threading.Tasks;
using MyXamariApp.Models;
using MyXamariApp.Services;
using Xamarin.Forms;

namespace MyXamariApp.ViewModels
{
    /// <summary>
    /// Formulario para agregar (INSERT) o editar (UPDATE) una ciudad.
    /// </summary>
    public class CityEditViewModel : BaseViewModel
    {
        private readonly CityDatabase database = DependencyService.Get<CityDatabase>();

        private int id;
        private DateTime createdAt;

        private string name;
        public string Name { get => name; set => SetProperty(ref name, value); }

        private string country;
        public string Country { get => country; set => SetProperty(ref country, value); }

        private string notes;
        public string Notes { get => notes; set => SetProperty(ref notes, value); }

        public Command SaveCommand { get; }
        public Command CancelCommand { get; }

        public CityEditViewModel()
        {
            Title = "Nueva ciudad";
            SaveCommand = new Command(async () => await SaveAsync());
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        public async Task LoadAsync(int cityId)
        {
            var city = await database.GetAsync(cityId);
            if (city == null)
                return;

            id = city.Id;
            createdAt = city.CreatedAt;
            Name = city.Name;
            Country = city.Country;
            Notes = city.Notes;
            Title = "Editar ciudad";
        }

        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                await Shell.Current.DisplayAlert("Falta información", "Escribe el nombre de la ciudad.", "OK");
                return;
            }

            await database.SaveAsync(new City
            {
                Id = id,
                Name = Name.Trim(),
                Country = Country?.Trim(),
                Notes = Notes?.Trim(),
                CreatedAt = createdAt
            });

            await Shell.Current.GoToAsync("..");
        }
    }
}
