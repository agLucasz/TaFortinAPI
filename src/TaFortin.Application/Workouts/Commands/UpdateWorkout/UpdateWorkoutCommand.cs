using MediatR;
using TaFortin.Application.Workouts.Commands.CreateWorkout;
using TaFortin.Application.Workouts.DTOs;

namespace TaFortin.Application.Workouts.Commands.UpdateWorkout
{
    public class UpdateWorkoutCommand : IRequest<WorkoutDto>
    {
        public int WorkoutId { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<CreateWorkoutExerciseItemCommand> Exercises { get; set; } = new();
    }
}
