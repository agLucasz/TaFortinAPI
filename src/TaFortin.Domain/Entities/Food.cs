using TaFortin.Domain.Enums;
using TaFortin.Domain.ValueObjects;

namespace TaFortin.Domain.Entities
{
    /// <summary>Alimento do catálogo. Os valores nutricionais são por 100 g.</summary>
    public class Food
    {
        public const decimal ReferenceQuantity = 100m;

        public int FoodId { get; set; }
        public string Name { get; set; } = string.Empty;

        /// <summary>Nome normalizado (maiúsculas, sem acentos) usado na busca.</summary>
        public string SearchName { get; set; } = string.Empty;

        public FoodSource Source { get; set; } = FoodSource.Catalog;

        /// <summary>Código de barras, para alimentos importados do Open Food Facts.</summary>
        public string? ExternalId { get; set; }

        /// <summary>Dono do alimento cadastrado pelo usuário; <c>null</c> nos alimentos públicos.</summary>
        public int? UserId { get; set; }

        public decimal Calories { get; set; } // kcal per 100 g
        public decimal Protein { get; set; } // g per 100 g
        public decimal Carbohydrates { get; set; } // g per 100 g
        public decimal Fat { get; set; } // g per 100 g

        public bool Active { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        /// <summary>Nutrientes de uma porção de <paramref name="quantity"/> gramas.</summary>
        public Nutrients NutrientsFor(decimal quantity)
        {
            var factor = quantity / ReferenceQuantity;
            return new Nutrients(Calories * factor, Protein * factor, Carbohydrates * factor, Fat * factor);
        }

        /// <summary>Alimentos públicos servem para todos; os cadastrados pelo usuário, só para o dono.</summary>
        public bool IsAvailableTo(int userId) => Active && (UserId is null || UserId == userId);
    }
}
