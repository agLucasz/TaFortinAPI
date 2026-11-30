using TaFortin.Domain.Enums;

namespace TaFortin.Domain.Entities
{
    /// <summary>Refeição do plano alimentar (ex.: café da manhã às 07:00). Um tipo por plano; a ordem do dia segue o tipo.</summary>
    public class Meal
    {
        public int MealId { get; set; }
        public int MealPlanId { get; set; }
        public MealType MealType { get; set; }
        public TimeOnly? Time { get; set; }
    }
}
