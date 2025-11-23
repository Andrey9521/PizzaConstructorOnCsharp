using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PizzaConstructor.Models;
using PizzaConstructor.Views;


namespace PizzaConstructor.ViewsModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<PizzaIngredient> ingredients;

        [ObservableProperty] 
        private decimal totalPrice;

        private Order currentOrder = new();

        public MainViewModel()
        {
            LoadIngredients();
        }

        private void LoadIngredients()
        {
            Ingredients = new ObservableCollection<PizzaIngredient>()
            {
                new PizzaIngredient
                    { Id = 1, Name = "Тонке тісто", Category = "Тісто", Price = 50, ImagePath = "dough_rolling.png" },
                new PizzaIngredient
                    { Id = 2, Name = "Товсте тісто", Category = "Тісто", Price = 60, ImagePath = "dough_rolling.png" },
                new PizzaIngredient
                    { Id = 3, Name = "Томатний соус", Category = "Соус", Price = 20, ImagePath = "tomato_sauce.png" },
                new PizzaIngredient
                    { Id = 4, Name = "Вершковий соус", Category = "Соус", Price = 25, ImagePath = "cream.png" },
                new PizzaIngredient
                    { Id = 5, Name = "Пепероні", Category = "М'ясо", Price = 45, ImagePath = "pepperoni.png" },
                new PizzaIngredient { Id = 6, Name = "Шинка", Category = "М'ясо", Price = 40, ImagePath = "ham.png" },
                new PizzaIngredient
                    { Id = 7, Name = "Курка", Category = "М'ясо", Price = 35, ImagePath = "chicken_leg.png" },
                new PizzaIngredient
                    { Id = 8, Name = "Томати", Category = "Овочі", Price = 15, ImagePath = "tomato.png" },
                new PizzaIngredient
                    { Id = 9, Name = "Гриби", Category = "Овочі", Price = 20, ImagePath = "mushrooms.png" },
                new PizzaIngredient
                    { Id = 10, Name = "Перець", Category = "Овочі", Price = 15, ImagePath = "red_chili_pepper.png" },
                new PizzaIngredient
                    { Id = 11, Name = "Моцарела", Category = "Сир", Price = 30, ImagePath = "mozzarella.png" },
                new PizzaIngredient { Id = 12, Name = "Чеддер", Category = "Сир", Price = 35, ImagePath = "cheese.png" }
            };
        }
        [RelayCommand]
        private void ToggleIngredient(PizzaIngredient ingredient)
        {
            ingredient.IsSelected = !ingredient.IsSelected;

            if (ingredient.IsSelected)
            {
                currentOrder.AddIngredient(ingredient);
            }
            else
            {
                currentOrder.RemoveIngredient(ingredient);
            }

            TotalPrice = currentOrder.TotalPrice;
        }

        [RelayCommand]
        private async Task CreateOrdeer()
        {
            if (currentOrder.SelectedIngredients.Count == 0)
            {
                await Shell.Current.DisplayAlert("Помилка", "Виберіть хочаб один інгредієнт!", "Ok");
                return;

            }

            await Shell.Current.GoToAsync(nameof(ReceiptPage), new Dictionary<string, object>()
            {
                { "Order", currentOrder }
            });

        }

        [RelayCommand]
        private async Task ShowSummary()
        {
            await Shell.Current.GoToAsync(nameof(SummaryPage), new Dictionary<string, object>()
            {
                { "Order", currentOrder }
            });
        }


    }
}
