using MediatR;
using TaFortin.Application.Nutrition.DTOs;

namespace TaFortin.Application.Nutrition.Queries.GetNutritionHistory
{
    /// <summary>Consumo por dia de <see cref="From"/> a <see cref="To"/> (inclusive, até 92 dias).</summary>
    public class GetNutritionHistoryQuery : IRequest<NutritionHistoryDto>
    {
        public const int MaximumDays = 92;

        public int UserId { get; set; }
        public DateOnly From { get; set; }
        public DateOnly To { get; set; }
    }
}
