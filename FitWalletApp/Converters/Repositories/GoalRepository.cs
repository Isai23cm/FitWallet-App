using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FitWalletApp.MVVM.Models;
using FitWalletApp.Converters.Repository;


namespace FitWalletApp.Converters.Repositories
{
    public class GoalRepository : IGoalRepository
    {
        private readonly SQLiteAsyncConnection _database;

        // Se inyecta la conexión a la base de datos
        public GoalRepository(SQLiteAsyncConnection database)
        {
            _database = database;
            // Se asegura que la tabla 'Goal' exista
            _database.CreateTableAsync<Goal>().Wait();
        }

        public Task<List<Goal>> GetAllGoalsAsync()
        {
            return _database.Table<Goal>().ToListAsync();
        }

        public Task<Goal> GetGoalByIdAsync(int id)
        {
            return _database.Table<Goal>().Where(i => i.Id == id).FirstOrDefaultAsync();
        }

        public Task<int> SaveGoalAsync(Goal goal)
        {
            if (goal.Id != 0)
            {
                // Actualizar meta existente
                return _database.UpdateAsync(goal);
            }
            else
            {
                // Insertar nueva meta
                return _database.InsertAsync(goal);
            }
        }

        public Task<int> DeleteGoalAsync(Goal goal)
        {
            return _database.DeleteAsync(goal);
        }

        public async Task<bool> UpdateGoalProgressAsync(int goalId, decimal amount)
        {
            var goal = await GetGoalByIdAsync(goalId);

            if (goal == null)
            {
                return false;
            }

            // Sumar la cantidad aportada al progreso actual
            goal.CurrentProgress += amount;

            // Asegurar que el progreso no exceda la meta
            if (goal.CurrentProgress > goal.TargetAmount)
            {
                goal.CurrentProgress = goal.TargetAmount;
            }

            var result = await SaveGoalAsync(goal);
            return result > 0;
        }
    }
}
