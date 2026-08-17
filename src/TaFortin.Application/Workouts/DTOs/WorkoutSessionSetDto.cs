namespace TaFortin.Application.Workouts.DTOs
{
    public class WorkoutSessionSetDto
    {
        public int WorkoutSessionSetId { get; set; }
        public int SetNumber { get; set; }
        public int ActualReps { get; set; }
        public decimal ActualWeight { get; set; }
    }
}
