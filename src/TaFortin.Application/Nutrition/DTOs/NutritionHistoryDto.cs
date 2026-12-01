namespace TaFortin.Application.Nutrition.DTOs
{
    /// <summary>Consumo dia a dia em um período, com as médias dos dias registrados.</summary>
    public class NutritionHistoryDto
    {
        public DateOnly From { get; set; }
        public DateOnly To { get; set; }

        /// <summary>Metas atuais (do plano ou sugeridas pelo perfil); <c>null</c> sem nenhum dos dois.</summary>
        public NutritionTargetsDto? Targets { get; set; }

        /// <summary>Todos os dias do período, inclusive os sem registro.</summary>
        public List<NutritionHistoryDayDto> Days { get; set; } = new();

        /// <summary>Média só dos dias que têm algum alimento registrado.</summary>
        public NutrientsDto Average { get; set; } = new();

        /// <summary>Média de água (ml) dos dias que têm água registrada.</summary>
        public int AverageWater { get; set; }

        public int LoggedDays { get; set; }

        /// <summary>Dias registrados com calorias até 10% acima ou abaixo da meta.</summary>
        public int DaysWithinCalorieTarget { get; set; }
    }
}
