using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FitWalletApp.MVVM.Models;

namespace FitWalletApp.Services
{
    public interface ITransactionRepository
    {
        Task<List<Transaction>> GetAllTransactionsAsync();
        Task<int> SaveTransactionAsync(Transaction transaction);
        Task<decimal> GetTotalIncomesAsync();
        Task<decimal> GetTotalExpensesAsync();
    }
}
