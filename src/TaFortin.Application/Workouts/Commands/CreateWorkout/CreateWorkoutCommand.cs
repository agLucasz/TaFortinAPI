using MediatR;
using TaFortin.Application.Workouts.DTOs;

namespace TaFortin.Application.Workouts.Commands.CreateWorkout
{
    public class CreateWorkoutCommand : IRequest<WorkoutDto>
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<CreateWorkoutExerciseItemCommand> Exercises { get; set; } = new();
    }
}
