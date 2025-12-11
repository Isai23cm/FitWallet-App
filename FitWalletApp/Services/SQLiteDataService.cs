using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using FitWalletApp.MVVM.Models;

namespace FitWalletApp.Services
{
    public class SQLiteDataService
    {
        private SQLiteAsyncConnection _database;
        private const string DB_NAME = "ExpenseTracker.db3";

        // Ruta de la base de datos
        private string DatabasePath =>
            Path.Combine(FileSystem.AppDataDirectory, DB_NAME);

        public async Task InitializeAsync()
        {
            if (_database != null)
                return;

            _database = new SQLiteAsyncConnection(DatabasePath,
                                                  SQLiteOpenFlags.Create |
                                                  SQLiteOpenFlags.ReadWrite |
                                                  SQLiteOpenFlags.SharedCache);

            await _database.CreateTableAsync<Transaction>();
            await _database.CreateTableAsync<Goal>();
        }

        // Funciones de Transacciones
        public Task<int> AddTransactionAsync(Transaction transaction) =>
            _database.InsertAsync(transaction);

        public Task<List<Transaction>> GetAllTransactionsAsync() =>
            _database.Table<Transaction>().OrderByDescending(t => t.Date).ToListAsync();

        // Lógica para totales (implementar en el ViewModel para calcular)
        // El servicio solo recupera los datos necesarios
        // ...

        // Funciones de Metas
        public Task<int> AddGoalAsync(Goal goal) =>
            _database.InsertAsync(goal);

        public Task<List<Goal>> GetAllGoalsAsync() =>
            _database.Table<Goal>().ToListAsync();

        public Task<int> UpdateGoalAsync(Goal goal) =>
            _database.UpdateAsync(goal);
    }
}
