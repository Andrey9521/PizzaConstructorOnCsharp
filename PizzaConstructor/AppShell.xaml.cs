using PizzaConstructor.Views;
namespace PizzaConstructor
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(ReceiptPage), typeof(ReceiptPage));
            Routing.RegisterRoute(nameof(SummaryPage), typeof(SummaryPage));
        }
    }
}
