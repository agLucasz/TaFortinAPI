using MediatR;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Domain.Enums;

namespace TaFortin.Application.Nutrition.Commands.UpdateFoodLog
{
    /// <summary>Corrige a quantidade de um registro do diário ou move-o para outra refeição do mesmo dia.</summary>
    public class UpdateFoodLogCommand : IRequest<FoodLogDto>
    {
        public int FoodLogId { get; set; }
        public int UserId { get; set; }
        public decimal Quantity { get; set; } // grams
        public MealType MealType { get; set; }
    }
}
