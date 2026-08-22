namespace TaFortin.Application.Workouts.DTOs
{
    public class WorkoutSessionExerciseDto
    {
        public int WorkoutSessionExerciseId { get; set; }
        public int ExerciseId { get; set; }
        public int Sequence { get; set; }
        public List<WorkoutSessionSetDto> Sets { get; set; } = new();
    }
}
