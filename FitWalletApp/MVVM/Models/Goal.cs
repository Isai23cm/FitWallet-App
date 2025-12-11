using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitWalletApp.MVVM.Models
{
    public class Goal
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal CurrentProgress { get; set; }
        public DateTime Deadline { get; set; }

        // Propiedad calculada 1: Estado de completado (ya la tenías)
        public bool IsCompleted => CurrentProgress >= TargetAmount;

        // Propiedad calculada 2: Cantidad restante
        public decimal RemainingAmount => TargetAmount - CurrentProgress;

        // Propiedad calculada 3: Porcentaje de progreso (para ProgressBar)
        public double ProgressPercentage
        {
            get
            {
                if (TargetAmount == 0) return 0;
                // Devolvemos el porcentaje como un valor entre 0 y 1
                return (double)CurrentProgress / (double)TargetAmount;
            }
        }
    }
}
