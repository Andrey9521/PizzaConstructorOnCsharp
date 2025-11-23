
namespace PizzaConstructor.Models
{
    public class Order
    {
        public List<PizzaIngredient> SelectedIngredients { get; set; } = new();
        public decimal TotalPrice => SelectedIngredients.Sum(i => i.Price);

        public void AddIngredient(PizzaIngredient ingredient)
        {
            if (!SelectedIngredients.Contains(ingredient))
            {
                SelectedIngredients.Add(ingredient);
            }
        }

        public void RemoveIngredient(PizzaIngredient ingredient)
        {
            SelectedIngredients.Remove(ingredient);
        }
    }
}
