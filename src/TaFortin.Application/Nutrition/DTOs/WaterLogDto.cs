namespace TaFortin.Application.Nutrition.DTOs
{
    public class WaterLogDto
    {
        public int WaterLogId { get; set; }
        public int Amount { get; set; } // milliliters
        public DateOnly Date { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
