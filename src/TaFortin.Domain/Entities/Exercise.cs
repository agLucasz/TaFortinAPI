using TaFortin.Domain.Enums;

namespace TaFortin.Domain.Entities
{
    public class Exercise
    {
        public int ExerciseId { get; set; }
        public string ExternalId { get; set; } = string.Empty;
        public ExerciseSource Source { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public MuscleGroup MuscleGroup { get; set; }
        public string? GifUrl { get; set; }
        
        public bool Active { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? LastSyncedDate { get; set; }
    }
}
