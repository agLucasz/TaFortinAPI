namespace TaFortin.Application.Workouts.Commands.CreateWorkout
{
    public class CreateWorkoutSetItemCommand
    {
        public int SetNumber { get; set; }
        public int Reps { get; set; }
        public decimal TargetWeight { get; set; }
        public int RestDuration { get; set; }
    }
}
