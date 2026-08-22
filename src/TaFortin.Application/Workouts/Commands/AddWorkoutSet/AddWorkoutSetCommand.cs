using MediatR;
using TaFortin.Application.Workouts.DTOs;

namespace TaFortin.Application.Workouts.Commands.AddWorkoutSet
{
    public class AddWorkoutSetCommand : IRequest<WorkoutSessionSetDto>
    {
        public int WorkoutSessionId { get; set; }
        public int WorkoutSessionExerciseId { get; set; }
        public int UserId { get; set; }
        public int SetNumber { get; set; }
        public int ActualReps { get; set; }
        public decimal ActualWeight { get; set; }
    }
}
