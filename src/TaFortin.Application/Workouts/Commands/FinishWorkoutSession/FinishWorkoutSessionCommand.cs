using MediatR;
using TaFortin.Application.Workouts.DTOs;

namespace TaFortin.Application.Workouts.Commands.FinishWorkoutSession
{
    public class FinishWorkoutSessionCommand : IRequest<WorkoutSessionDto>
    {
        public int WorkoutSessionId { get; set; }
        public int UserId { get; set; }
    }
}
