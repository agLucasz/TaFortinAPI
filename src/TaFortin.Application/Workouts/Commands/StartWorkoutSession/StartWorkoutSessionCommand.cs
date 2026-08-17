using MediatR;
using TaFortin.Application.Workouts.DTOs;

namespace TaFortin.Application.Workouts.Commands.StartWorkoutSession
{
    public class StartWorkoutSessionCommand : IRequest<WorkoutSessionDto>
    {
        public int WorkoutId { get; set; }
        public int UserId { get; set; }
    }
}
