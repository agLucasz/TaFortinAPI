using TaFortin.Domain.Enums;

namespace TaFortin.Domain.Entities
{
    /// <summary>Alimento consumido pelo usuário em um dia (diário alimentar).</summary>
    public class FoodLog
    {
        public int FoodLogId { get; set; }
        public int UserId { get; set; }
        public int FoodId { get; set; }
        public MealType MealType { get; set; }
        public decimal Quantity { get; set; } // grams
        public DateOnly Date { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
