using TaFortin.Application.Common.Models;

namespace TaFortin.Application.Common.Interfaces
{
    /// <summary>Base colaborativa de alimentos industrializados (openfoodfacts.org).</summary>
    public interface IOpenFoodFactsService
    {
        /// <summary>Produtos vendidos no Brasil cujo nome combina com a busca.</summary>
        Task<IReadOnlyList<OpenFoodFactsSearchHit>> SearchAsync(string search, int pageSize, CancellationToken cancellationToken = default);

        /// <summary>Produto pelo código de barras; <c>null</c> quando não existe ou não tem tabela nutricional.</summary>
        Task<OpenFoodFactsProduct?> GetByBarcodeAsync(string barcode, CancellationToken cancellationToken = default);
    }
}
