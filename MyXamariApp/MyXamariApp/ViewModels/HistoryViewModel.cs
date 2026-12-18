using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using MyXamariApp.Models;
using MyXamariApp.Services;
using Xamarin.Forms;

namespace MyXamariApp.ViewModels
{
    /// <summary>
    /// Historial de consultas del clima guardado en la tabla Consultas de SQLite.
    /// </summary>
    public class HistoryViewModel : BaseViewModel
    {
        private readonly CityDatabase database = DependencyService.Get<CityDatabase>();

        public ObservableCollection<CityFilter> Filters { get; } = new ObservableCollection<CityFilter>();
        public ObservableCollection<HistoryItem> Items { get; } = new ObservableCollection<HistoryItem>();

        private CityFilter selectedFilter;
        public CityFilter SelectedFilter
        {
            get => selectedFilter;
            set
            {
                // Al cambiar el filtro se vuelve a consultar la base de datos
                if (SetProperty(ref selectedFilter, value) && value != null && !loadingFilters)
                    LoadCommand.Execute(null);
            }
        }

        private string summary;
        public string Summary { get => summary; set => SetProperty(ref summary, value); }

        private string average;
        public string Average { get => average; set => SetProperty(ref average, value); }

        private string maximum;
        public string Maximum { get => maximum; set => SetProperty(ref maximum, value); }

        private string minimum;
        public string Minimum { get => minimum; set => SetProperty(ref minimum, value); }

        private bool hasItems;
        public bool HasItems { get => hasItems; set => SetProperty(ref hasItems, value); }

        public Command LoadCommand { get; }
        public Command ClearCommand { get; }

        private bool loadingFilters;

        public HistoryViewModel()
        {
            Title = "Historial";
            LoadCommand = new Command(async () => await LoadAsync());
            ClearCommand = new Command(async () => await ClearAsync());
        }

        // Llena el filtro con "Todas las ciudades" + las ciudades de la tabla y carga el historial
        public async Task InitializeAsync()
        {
            int previousId = SelectedFilter?.Id ?? 0;

            loadingFilters = true;
            Filters.Clear();
            Filters.Add(new CityFilter { Id = 0, Name = "Todas las ciudades" });
            foreach (var city in await database.GetAllAsync())
                Filters.Add(new CityFilter { Id = city.Id, Name = city.Name });

            CityFilter selected = Filters[0];
            foreach (var filter in Filters)
                if (filter.Id == previousId)
                    selected = filter;
            SelectedFilter = selected;
            loadingFilters = false;

            await LoadAsync();
        }

        private async Task LoadAsync()
        {
            IsBusy = true;
            try
            {
                int cityId = SelectedFilter?.Id ?? 0;

                // SELECT ... FROM Consultas INNER JOIN Ciudades ...
                var list = await database.GetHistoryAsync(cityId);
                Items.Clear();
                foreach (var item in list)
                    Items.Add(item);
                HasItems = Items.Count > 0;

                // SELECT COUNT(*), AVG(...), MAX(...), MIN(...) FROM Consultas ...
                var stats = await database.GetStatsAsync(cityId);
                Summary = stats.Total == 1 ? "1 consulta guardada" : $"{stats.Total} consultas guardadas";
                Average = FormatTemperature(stats.Average);
                Maximum = FormatTemperature(stats.Maximum);
                Minimum = FormatTemperature(stats.Minimum);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ClearAsync()
        {
            if (!HasItems)
                return;

            int cityId = SelectedFilter?.Id ?? 0;
            string which = cityId == 0 ? "todo el historial" : $"el historial de {SelectedFilter.Name}";
            bool confirm = await Shell.Current.DisplayAlert("Borrar historial", $"¿Seguro que quieres borrar {which}?", "Borrar", "Cancelar");
            if (!confirm)
                return;

            await database.ClearHistoryAsync(cityId);
            await LoadAsync();
        }

        private static string FormatTemperature(double? value) =>
            value.HasValue ? $"{Math.Round(value.Value, 1)} °C" : "—";
    }
}
