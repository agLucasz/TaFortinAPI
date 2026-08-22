namespace TaFortin.Domain.Entities
{
    public class WorkoutSessionSet
    {
        public int WorkoutSessionSetId { get; set; }
        public int WorkoutSessionExerciseId { get; set; }
        public int SetNumber { get; set; }
        public int ActualReps { get; set; }
        public decimal ActualWeight { get; set; }
    }
}
