using PizzaConstructor.Models;
using PizzaConstructor.ViewModels;


namespace PizzaConstructor.Views;

[QueryProperty(nameof(Order), "Order")]
public partial class SummaryPage : ContentPage
{
    public Order Order
    {
        get => BindingContext as Order;
        set => BindingContext = new SummaryViewModel(value);
    }

    public SummaryPage()
    {
        InitializeComponent();
    }
}