using MediatR;
using TaFortin.Application.Nutrition.Commands.CreateFood;
using TaFortin.Application.Nutrition.DTOs;

namespace TaFortin.Application.Nutrition.Commands.UpdateFood
{
    /// <summary>Altera um alimento cadastrado pelo usuário e substitui as medidas caseiras dele.</summary>
    public class UpdateFoodCommand : IRequest<FoodDto>, IFoodCommand
    {
        public int FoodId { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Carbohydrates { get; set; }
        public decimal Fat { get; set; }
        public List<FoodServingItemCommand> Servings { get; set; } = new();
    }
}
