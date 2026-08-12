using TaFortin.Domain.Enums;

namespace TaFortin.Application.Exercises.DTOs
{
    public class ExerciseDto
    {
        public int ExerciseId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public MuscleGroup MuscleGroup { get; set; }
        public string? GifUrl { get; set; }
    }
}
