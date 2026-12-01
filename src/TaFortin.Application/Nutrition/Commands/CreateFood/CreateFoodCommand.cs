using MediatR;
using TaFortin.Application.Nutrition.DTOs;

namespace TaFortin.Application.Nutrition.Commands.CreateFood
{
    /// <summary>Cadastra um alimento do usuário; os valores nutricionais são por 100 g.</summary>
    public class CreateFoodCommand : IRequest<FoodDto>, IFoodCommand
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Carbohydrates { get; set; }
        public decimal Fat { get; set; }
        public List<FoodServingItemCommand> Servings { get; set; } = new();
    }
}
