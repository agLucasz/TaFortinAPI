using TaFortin.Domain.Entities;

namespace TaFortin.Application.Common.Interfaces
{
    public interface IFoodRepository
    {
        /// <summary>Alimentos ativos cujo nome contém todas as palavras de <paramref name="search"/>, em ordem alfabética.</summary>
        Task<IReadOnlyList<Food>> SearchAsync(string? search, int take, CancellationToken cancellationToken = default);

        /// <summary>Alimentos (ativos ou não) pelos ids, para montar planos e registros já existentes.</summary>
        Task<IReadOnlyDictionary<int, Food>> GetByIdsAsync(IEnumerable<int> foodIds, CancellationToken cancellationToken = default);
    }
}
