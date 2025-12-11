using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitWalletApp.MVVM.Models;
using FitWalletApp.Services;
using Microcharts;
using SkiaSharp;
using System.Collections.ObjectModel;

namespace FitWalletApp.MVVM.ViewModels
{
    public partial class ReportsViewModel : BaseViewModel
    {
        private readonly SQLiteDataService _dataService;

        // Propiedades para los gráficos
        [ObservableProperty]
        private Chart _incomeExpenseChart; // Para Gráfico de Barras

        [ObservableProperty]
        private Chart _categoryExpenseChart; // Para Gráfico Circular

        // Lista Resumen por Categoría
        [ObservableProperty]
        private ObservableCollection<(string Category, decimal Total)> _categorySummary;

        public ReportsViewModel(SQLiteDataService dataService)
        {
            Title = "Reportes y Análisis";
            _dataService = dataService;
            LoadReportsDataCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadReportsData()
        {
            IsBusy = true;
            await _dataService.InitializeAsync();
            var allTransactions = await _dataService.GetAllTransactionsAsync();

            // 1. Gráfico de Barras (Ingresos vs Gastos por Mes)
            GenerateIncomeExpenseChart(allTransactions);

            // 2. Gráfico Circular y Resumen (Gastos por Categoría)
            GenerateCategoryExpenseChart(allTransactions);

            IsBusy = false;
        }

        private void GenerateIncomeExpenseChart(List<Transaction> transactions)
        {
            var entries = new List<ChartEntry>();

            // Agrupar Ingresos y Gastos por Mes (Últimos 6 meses, como en el mockup)
            var lastSixMonthsData = transactions
                .Where(t => t.Date >= DateTime.Now.AddMonths(-6))
                .GroupBy(t => t.Date.ToString("MMM yyyy")) // Agrupa por "Nov 2025"
                .OrderBy(g => g.Min(t => t.Date));

            foreach (var group in lastSixMonthsData)
            {
                var monthLabel = group.Key;
                var totalIncome = group.Where(t => t.Type == "Ingreso").Sum(t => t.Amount);
                var totalExpense = group.Where(t => t.Type == "Gasto").Sum(t => t.Amount);

                // Entry para Ingresos
                entries.Add(new ChartEntry((float)totalIncome)
                {
                    Label = monthLabel,
                    ValueLabel = totalIncome.ToString("C0"),
                    Color = SKColor.Parse("#7ED321"), // Verde
                    TextColor = SKColors.Transparent
                });

                // Entry para Gastos
                entries.Add(new ChartEntry((float)totalExpense)
                {
                    Label = monthLabel,
                    ValueLabel = totalExpense.ToString("C0"),
                    Color = SKColor.Parse("#D0021B"), // Rojo
                    TextColor = SKColors.Transparent
                });
            }

            // Chart de barras
            IncomeExpenseChart = new BarChart
            {
                Entries = entries,
                LabelOrientation = Orientation.Horizontal,
                ValueLabelOrientation = Orientation.Horizontal,
                // Opcional: Personalizar el estilo
               
            };
        }

        private void GenerateCategoryExpenseChart(List<Transaction> transactions)
        {
            var expenseData = transactions
                .Where(t => t.Type == "Gasto" && !string.IsNullOrWhiteSpace(t.Category))
                .GroupBy(t => t.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Total = g.Sum(t => t.Amount)
                })
                .OrderByDescending(x => x.Total)
                .ToList();

            // 1. Gráfico Circular (Donut Chart)
            var entries = new List<ChartEntry>();
            var colors = new List<SKColor>
            {
                SKColor.Parse("#50E3C2"), SKColor.Parse("#4A90E2"), SKColor.Parse("#9013FE"),
                SKColor.Parse("#D0021B"), SKColor.Parse("#F5A623"), SKColor.Parse("#7ED321")
            };
            int colorIndex = 0;

            foreach (var item in expenseData)
            {
                entries.Add(new ChartEntry((float)item.Total)
                {
                    Label = item.Category,
                    ValueLabel = item.Total.ToString("C"),
                    Color = colors[colorIndex % colors.Count]
                });
                colorIndex++;
            }

            CategoryExpenseChart = new DonutChart
            {
                Entries = entries,
                HoleRadius = 0.5f,
                LabelTextSize = 25
            };

            // 2. Lista Resumen por Categoría
            CategorySummary = new ObservableCollection<(string Category, decimal Total)>(
                expenseData.Select(x => (x.Category, x.Total))
            );
        }
    }
}
