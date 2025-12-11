using SQLite;
using FitWalletApp.MVVM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitWalletApp.Services
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly SQLiteAsyncConnection _database;

        public TransactionRepository(SQLiteAsyncConnection database)
        {
            _database = database;
            _database.CreateTableAsync<Transaction>().Wait();
        }

        public Task<List<Transaction>> GetAllTransactionsAsync()
        {
            // Ordenar por fecha descendente para los "Movimientos Recientes"
            return _database.Table<Transaction>().OrderByDescending(t => t.Date).ToListAsync();
        }

        public Task<int> SaveTransactionAsync(Transaction transaction)
        {
            return _database.InsertAsync(transaction);
        }

        public async Task<decimal> GetTotalIncomesAsync()
        {
            var incomes = await _database.Table<Transaction>()
                                         .Where(t => t.Type == "Ingreso")
                                         .ToListAsync();
            return incomes.Sum(t => t.Amount);
        }

        public async Task<decimal> GetTotalExpensesAsync()
        {
            var expenses = await _database.Table<Transaction>()
                                          .Where(t => t.Type == "Gasto")
                                          .ToListAsync();
            return expenses.Sum(t => t.Amount);
        }
    }
}
