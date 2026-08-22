namespace TaFortin.Application.Workouts.DTOs
{
    public class WorkoutDto
    {
        public int WorkoutId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<WorkoutExerciseDto> Exercises { get; set; } = new();
    }
}
