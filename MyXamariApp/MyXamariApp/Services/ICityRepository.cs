using System.Collections.Generic;
using System.Threading.Tasks;
using MyXamariApp.Models;

namespace MyXamariApp.Services
{
    /// <summary>
    /// Operaciones para guardar y leer ciudades. Los ViewModels solo conocen esta interfaz,
    /// así se puede cambiar de dónde vienen los datos sin tocar las pantallas.
    /// </summary>
    public interface ICityRepository
    {
        Task<List<City>> GetAllAsync();
        Task<City> GetAsync(int id);
        Task<int> SaveAsync(City city);
        Task<int> DeleteAsync(City city);
    }
}
