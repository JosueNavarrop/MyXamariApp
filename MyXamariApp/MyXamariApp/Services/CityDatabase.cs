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
    /// Tiene dos tablas relacionadas:
    ///   Ciudades  (1) ──< (muchas) Consultas
    /// La base de datos y las tablas se crean solas la primera vez que se usan,
    /// así que no hace falta ningún administrador de base de datos.
    /// </summary>
    public class CityDatabase
    {
        public const string FileName = "miclima.db3";

        public static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, FileName);

        // Tabla Consultas creada con SQL para declarar la llave foránea hacia Ciudades.
        // ON DELETE CASCADE: si se borra una ciudad, se borran también sus consultas.
        private const string CreateQueriesTableSql = @"
            CREATE TABLE IF NOT EXISTS Consultas (
                Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                CityId       INTEGER NOT NULL REFERENCES Ciudades(Id) ON DELETE CASCADE,
                Location     VARCHAR,
                Temperature  FLOAT,
                FeelsLike    FLOAT,
                Humidity     INTEGER,
                WindSpeed    FLOAT,
                WeatherCode  INTEGER,
                Description  VARCHAR,
                ForecastJson VARCHAR,
                QueriedAt    BIGINT
            )";

        private const string CreateQueriesIndexSql =
            "CREATE INDEX IF NOT EXISTS IX_Consultas_CityId ON Consultas (CityId)";

        private readonly SemaphoreSlim initLock = new SemaphoreSlim(1, 1);
        private SQLiteAsyncConnection connection;

        // Abre la conexión, crea las tablas si no existen y agrega datos iniciales si está vacía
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

                    // SQLite trae las llaves foráneas apagadas por defecto
                    await db.ExecuteAsync("PRAGMA foreign_keys = ON");

                    await db.CreateTableAsync<City>();
                    await db.ExecuteAsync(CreateQueriesTableSql);
                    await db.ExecuteAsync(CreateQueriesIndexSql);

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

        // ==================== Tabla Ciudades ====================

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

        // Borra la ciudad y su historial en una sola transacción
        public async Task DeleteAsync(City city)
        {
            var db = await GetConnectionAsync();
            await db.RunInTransactionAsync(tran =>
            {
                tran.Execute("DELETE FROM Consultas WHERE CityId = ?", city.Id);
                tran.Delete(city);
            });
        }

        // ==================== Tabla Consultas ====================

        // INSERT INTO Consultas (...)
        public async Task SaveQueryAsync(WeatherQuery query)
        {
            var db = await GetConnectionAsync();
            await db.InsertAsync(query);
        }

        // Última consulta guardada de una ciudad (se usa cuando no hay Internet)
        public async Task<WeatherQuery> GetLastQueryAsync(int cityId)
        {
            var db = await GetConnectionAsync();
            var rows = await db.QueryAsync<WeatherQuery>(
                "SELECT * FROM Consultas WHERE CityId = ? ORDER BY QueriedAt DESC LIMIT 1", cityId);
            return rows.Count > 0 ? rows[0] : null;
        }

        // Historial con el nombre de la ciudad (JOIN). cityId = 0 significa "todas".
        public async Task<List<HistoryItem>> GetHistoryAsync(int cityId)
        {
            var db = await GetConnectionAsync();
            return await db.QueryAsync<HistoryItem>(@"
                SELECT c.Id, c.CityId, ci.Name AS CityName, ci.Country AS Country,
                       c.Temperature, c.Humidity, c.WindSpeed, c.WeatherCode,
                       c.Description, c.QueriedAt
                FROM Consultas c
                INNER JOIN Ciudades ci ON ci.Id = c.CityId
                WHERE (? = 0 OR c.CityId = ?)
                ORDER BY c.QueriedAt DESC",
                cityId, cityId);
        }

        // Estadísticas de temperatura (COUNT, AVG, MAX, MIN). cityId = 0 significa "todas".
        public async Task<HistoryStats> GetStatsAsync(int cityId)
        {
            var db = await GetConnectionAsync();
            var rows = await db.QueryAsync<HistoryStats>(@"
                SELECT COUNT(*)         AS Total,
                       AVG(Temperature) AS Average,
                       MAX(Temperature) AS Maximum,
                       MIN(Temperature) AS Minimum
                FROM Consultas
                WHERE (? = 0 OR CityId = ?)",
                cityId, cityId);
            return rows.Count > 0 ? rows[0] : new HistoryStats();
        }

        // DELETE del historial. cityId = 0 significa "todas".
        public async Task<int> ClearHistoryAsync(int cityId)
        {
            var db = await GetConnectionAsync();
            return await db.ExecuteAsync("DELETE FROM Consultas WHERE (? = 0 OR CityId = ?)", cityId, cityId);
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
