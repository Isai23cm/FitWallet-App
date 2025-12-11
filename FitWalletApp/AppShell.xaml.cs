using FitWalletApp.MVVM.Views;

namespace FitWalletApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("register", typeof(RegisterPage));
            Routing.RegisterRoute("goals", typeof(GoalsPage));
            Routing.RegisterRoute("reports", typeof(ReportsPage));
            // NUEVA RUTA para la creación de metas
            Routing.RegisterRoute("newgoal", typeof(NewGoalPage));
        }
    }
}
