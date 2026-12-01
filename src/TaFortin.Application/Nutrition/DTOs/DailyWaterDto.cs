namespace TaFortin.Application.Nutrition.DTOs
{
    /// <summary>Água do dia, em ml.</summary>
    public class DailyWaterDto
    {
        public int Consumed { get; set; }

        /// <summary>Meta do plano ou a sugerida pelo peso; <c>null</c> sem plano nem perfil.</summary>
        public int? Target { get; set; }

        /// <summary>Do mais antigo para o mais recente.</summary>
        public List<WaterLogDto> Logs { get; set; } = new();
    }
}
