namespace TaFortin.Application.Workouts.DTOs
{
    public class WorkoutSetDto
    {
        public int WorkoutSetId { get; set; }
        public int SetNumber { get; set; }
        public int Reps { get; set; }
        public decimal TargetWeight { get; set; }
        public int RestDuration { get; set; } 
    }
}
