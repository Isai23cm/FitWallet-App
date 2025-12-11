using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace FitWalletApp.MVVM.Models
{
    public class Transaction
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        // Tipo: "Ingreso" o "Gasto"
        public string Type { get; set; }
        // Solo para Gastos
        public string Category { get; set; }
    }
}
