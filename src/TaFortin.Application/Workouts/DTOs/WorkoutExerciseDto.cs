namespace TaFortin.Application.Workouts.DTOs
{
    public class WorkoutExerciseDto
    {
        public int WorkoutExerciseId { get; set; }
        public int ExerciseId { get; set; }
        public int Sequence {  get; set; }
        public List<WorkoutSetDto> Sets { get; set; } = new();
    }
}
