using MediatR;

namespace TaFortin.Application.Nutrition.Commands.DeleteFood
{
    /// <summary>Inativa um alimento do usuário; planos e registros que já o usam continuam com ele.</summary>
    public class DeleteFoodCommand : IRequest
    {
        public int FoodId { get; set; }
        public int UserId { get; set; }
    }
}
