namespace TaFortin.Domain.Entities
{
    public class WorkoutSet
    {
        public int WorkoutSetId { get; set; }
        public int WorkoutExerciseId { get; set; }
        public int SetNumber { get; set; }
        public int Reps { get; set; }
        public decimal TargetWeight { get; set; }
        public int RestDuration { get; set; } // seconds
    }
}
