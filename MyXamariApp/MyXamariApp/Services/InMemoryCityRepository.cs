using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyXamariApp.Models;

namespace MyXamariApp.Services
{
    /// <summary>
    /// Guarda las ciudades solo en memoria (se pierden al cerrar la app).
    /// Sirve para el Feature 1; en el Feature 2 se reemplaza por SQLite.
    /// </summary>
    public class InMemoryCityRepository : ICityRepository
    {
        private readonly List<City> cities = new List<City>
        {
            new City { Id = 1, Name = "Ciudad de México", Country = "México", Latitude = 19.43, Longitude = -99.13, Notes = "Capital de México" },
            new City { Id = 2, Name = "Madrid", Country = "España", Latitude = 40.42, Longitude = -3.70 },
            new City { Id = 3, Name = "Buenos Aires", Country = "Argentina", Latitude = -34.60, Longitude = -58.38 },
            new City { Id = 4, Name = "Bogotá", Country = "Colombia", Latitude = 4.71, Longitude = -74.07 },
        };

        private int nextId = 5;

        public Task<List<City>> GetAllAsync() =>
            Task.FromResult(cities.OrderBy(c => c.Name).ToList());

        public Task<City> GetAsync(int id) =>
            Task.FromResult(cities.FirstOrDefault(c => c.Id == id));

        public Task<int> SaveAsync(City city)
        {
            if (city.Id == 0)
            {
                city.Id = nextId++;
                cities.Add(city);
            }
            else
            {
                var index = cities.FindIndex(c => c.Id == city.Id);
                if (index >= 0)
                    cities[index] = city;
                else
                    cities.Add(city);
            }
            return Task.FromResult(1);
        }

        public Task<int> DeleteAsync(City city) =>
            Task.FromResult(cities.RemoveAll(c => c.Id == city.Id));
    }
}
