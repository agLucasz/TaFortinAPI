using TaFortin.Domain.Enums;

namespace TaFortin.Application.Nutrition.DTOs
{
    /// <summary>Alimento do catálogo; valores por 100 g.</summary>
    public class FoodDto
    {
        public int FoodId { get; set; }
        public string Name { get; set; } = string.Empty;
        public FoodSource Source { get; set; }

        /// <summary>Cadastrado pelo usuário logado (pode editar e excluir).</summary>
        public bool IsCustom { get; set; }

        public decimal Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Carbohydrates { get; set; }
        public decimal Fat { get; set; }

        /// <summary>Medidas caseiras (ex.: "1 unidade" = 50 g).</summary>
        public List<FoodServingDto> Servings { get; set; } = new();
    }
}
