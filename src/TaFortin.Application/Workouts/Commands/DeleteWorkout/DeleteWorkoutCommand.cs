using MediatR;

namespace TaFortin.Application.Workouts.Commands.DeleteWorkout
{
    public class DeleteWorkoutCommand : IRequest
    {
        public int WorkoutId { get; set; }
        public int UserId { get; set; }
    }
}
