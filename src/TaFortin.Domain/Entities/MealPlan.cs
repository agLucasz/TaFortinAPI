namespace TaFortin.Domain.Entities
{
    /// <summary>Plano alimentar (dieta) do usuário, com as metas diárias.</summary>
    public class MealPlan
    {
        public int MealPlanId { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;

        public int CalorieTarget { get; set; } // kcal per day
        public int ProteinTarget { get; set; } // g per day
        public int CarbohydrateTarget { get; set; } // g per day
        public int FatTarget { get; set; } // g per day

        /// <summary>Meta de água em ml; <c>null</c> usa a sugerida pelo peso.</summary>
        public int? WaterTarget { get; set; }

        public bool Active { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
