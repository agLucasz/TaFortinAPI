namespace TaFortin.Application.Workouts.Commands.CreateWorkout
{
    public class CreateWorkoutExerciseItemCommand
    {
        public int ExerciseId { get; set; }
        public int Sequence { get; set; }
        public List<CreateWorkoutSetItemCommand> Sets { get; set; } = new();
    }
}
