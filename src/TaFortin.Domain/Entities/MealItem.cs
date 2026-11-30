namespace TaFortin.Domain.Entities
{
    /// <summary>Alimento planejado em uma refeição.</summary>
    public class MealItem
    {
        public int MealItemId { get; set; }
        public int MealId { get; set; }
        public int FoodId { get; set; }
        public decimal Quantity { get; set; } // grams
    }
}
