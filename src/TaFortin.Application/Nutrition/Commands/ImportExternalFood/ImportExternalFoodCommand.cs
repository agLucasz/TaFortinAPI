using MediatR;
using TaFortin.Application.Nutrition.DTOs;

namespace TaFortin.Application.Nutrition.Commands.ImportExternalFood
{
    /// <summary>
    /// Traz um produto do Open Food Facts para o catálogo pelo código de barras. Se ele já foi
    /// importado antes, devolve o alimento existente.
    /// </summary>
    public class ImportExternalFoodCommand : IRequest<FoodDto>
    {
        public int UserId { get; set; }
        public string Barcode { get; set; } = string.Empty;
    }
}
