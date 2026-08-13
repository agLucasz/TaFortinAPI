using TaFortin.Domain.Enums;

namespace TaFortin.Domain.Entities
{
    public class WorkoutSession
    {
        public int WorkoutSessionId { get; set; } 
        public int WorkoutId { get; set; }
        public int UserId { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public WorkoutSessionStatus Status {  get; set; }
    }
}
