namespace TaFortin.Domain.Entities
{
    /// <summary>Água bebida pelo usuário em um dia.</summary>
    public class WaterLog
    {
        public int WaterLogId { get; set; }
        public int UserId { get; set; }
        public int Amount { get; set; } // milliliters
        public DateOnly Date { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
