namespace TaFortin.Domain.Entities
{
    public class WorkoutSessionExercise
    {
        public int WorkoutSessionExerciseId { get; set; }
        public int WorkoutSessionId { get; set; }
        public int ExerciseId { get; set; }
        public int Sequence {  get; set; }
    }
}
