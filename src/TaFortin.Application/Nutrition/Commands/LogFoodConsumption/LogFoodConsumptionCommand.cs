using MediatR;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Domain.Enums;

namespace TaFortin.Application.Nutrition.Commands.LogFoodConsumption
{
    /// <summary>Registra no diário um ou mais alimentos consumidos em uma refeição do dia.</summary>
    public class LogFoodConsumptionCommand : IRequest<IEnumerable<FoodLogDto>>
    {
        public int UserId { get; set; }
        public DateOnly Date { get; set; }
        public MealType MealType { get; set; }
        public List<LogFoodItemCommand> Items { get; set; } = new();
    }
}
