using MediatR;

namespace TaFortin.Application.Nutrition.Commands.DeleteWaterLog
{
    public class DeleteWaterLogCommand : IRequest
    {
        public int WaterLogId { get; set; }
        public int UserId { get; set; }
    }
}
