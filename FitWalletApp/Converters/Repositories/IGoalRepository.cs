using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FitWalletApp.MVVM.Models;

namespace FitWalletApp.Converters.Repository
{
    public interface IGoalRepository
    {
        Task<List<Goal>> GetAllGoalsAsync();
        Task<Goal> GetGoalByIdAsync(int id);
        Task<int> SaveGoalAsync(Goal goal);
        Task<int> DeleteGoalAsync(Goal goal);

        // Operación clave: Actualiza el progreso sumando una cantidad
        Task<bool> UpdateGoalProgressAsync(int goalId, decimal amount);
    }
}
