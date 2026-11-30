using MediatR;

namespace TaFortin.Application.Nutrition.Commands.DeleteFoodLog
{
    public class DeleteFoodLogCommand : IRequest
    {
        public int FoodLogId { get; set; }
        public int UserId { get; set; }
    }
}
