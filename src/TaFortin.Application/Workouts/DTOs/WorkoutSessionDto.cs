using TaFortin.Domain.Enums;

namespace TaFortin.Application.Workouts.DTOs
{
    public class WorkoutSessionDto
    {
        public int WorkoutSessionId { get; set; }
        public int WorkoutId { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public WorkoutSessionStatus Status { get; set; }
        public List<WorkoutSessionExerciseDto> Exercises { get; set; } = new();
    }
}
