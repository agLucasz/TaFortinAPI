using MediatR;
using TaFortin.Application.Nutrition.DTOs;

namespace TaFortin.Application.Nutrition.Commands.LogWater
{
    public class LogWaterCommand : IRequest<WaterLogDto>
    {
        public int UserId { get; set; }
        public DateOnly Date { get; set; }
        public int Amount { get; set; } // milliliters
    }
}
