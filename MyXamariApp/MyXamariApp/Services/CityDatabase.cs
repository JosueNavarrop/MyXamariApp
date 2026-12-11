using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MyXamariApp.Models;
using SQLite;
using Xamarin.Essentials;

namespace MyXamariApp.Services
{
    /// <summary>
    /// Acceso a la base de datos SQLite local (archivo miclima.db3 dentro del teléfono).
    /// La base de datos y la tabla se crean solas la primera vez que se usan,
    /// así que no hace falta ningún administrador de base de datos.
    /// </summary>
    public class CityDatabase
    {
        public const string FileName = "miclima.db3";

        public static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, FileName);

        private readonly SemaphoreSlim initLock = new SemaphoreSlim(1, 1);
        private SQLiteAsyncConnection connection;

        // Abre la conexión, crea la tabla si no existe y agrega datos iniciales si está vacía
        private async Task<SQLiteAsyncConnection> GetConnectionAsync()
        {
            if (connection != null)
                return connection;

            await initLock.WaitAsync();
            try
            {
                if (connection == null)
                {
                    var db = new SQLiteAsyncConnection(DatabasePath,
                        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

                    await db.CreateTableAsync<City>();

                    if (await db.Table<City>().CountAsync() == 0)
                        await db.InsertAllAsync(GetInitialCities());

                    connection = db;
                }
                return connection;
            }
            finally
            {
                initLock.Release();
            }
        }

        // SELECT * FROM Ciudades ORDER BY Name
        public async Task<List<City>> GetAllAsync()
        {
            var db = await GetConnectionAsync();
            return await db.Table<City>().OrderBy(c => c.Name).ToListAsync();
        }

        // SELECT * FROM Ciudades WHERE Id = ?
        public async Task<City> GetAsync(int id)
        {
            var db = await GetConnectionAsync();
            return await db.Table<City>().Where(c => c.Id == id).FirstOrDefaultAsync();
        }

        // INSERT si es nueva, UPDATE si ya existe
        public async Task<int> SaveAsync(City city)
        {
            var db = await GetConnectionAsync();
            if (city.Id != 0)
                return await db.UpdateAsync(city);

            city.CreatedAt = DateTime.Now;
            return await db.InsertAsync(city);
        }

        // DELETE FROM Ciudades WHERE Id = ?
        public async Task<int> DeleteAsync(City city)
        {
            var db = await GetConnectionAsync();
            return await db.DeleteAsync(city);
        }

        private static IEnumerable<City> GetInitialCities()
        {
            var now = DateTime.Now;
            return new[]
            {
                new City { Name = "Ciudad de México", Country = "México", Notes = "Capital de México", CreatedAt = now },
                new City { Name = "Madrid", Country = "España", CreatedAt = now },
                new City { Name = "Buenos Aires", Country = "Argentina", CreatedAt = now },
                new City { Name = "Bogotá", Country = "Colombia", CreatedAt = now },
            };
        }
    }
}
