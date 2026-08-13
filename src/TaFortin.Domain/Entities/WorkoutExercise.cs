namespace TaFortin.Domain.Entities
{
    public class WorkoutExercise
    {
        public int WorkoutExerciseId { get; set; }
        public int WorkoutId { get; set; }
        public int ExerciseId { get; set; }
        public int Sequence {  get; set; }
    }
}
