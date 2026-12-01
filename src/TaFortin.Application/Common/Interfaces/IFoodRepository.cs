using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;

namespace TaFortin.Application.Common.Interfaces
{
    public interface IFoodRepository
    {
        /// <summary>
        /// Alimentos disponíveis para o usuário (públicos e os dele) cujo nome contém todas as palavras
        /// de <paramref name="search"/>, em ordem alfabética. Com <paramref name="onlyMine"/>, só os dele.
        /// </summary>
        Task<IReadOnlyList<Food>> SearchAsync(int userId, string? search, bool onlyMine, int take, CancellationToken cancellationToken = default);

        /// <summary>Alimentos (ativos ou não) pelos ids, para montar planos e registros já existentes.</summary>
        Task<IReadOnlyDictionary<int, Food>> GetByIdsAsync(IEnumerable<int> foodIds, CancellationToken cancellationToken = default);

        Task<Food?> GetByExternalIdAsync(FoodSource source, string externalId, CancellationToken cancellationToken = default);

        /// <summary>Medidas caseiras dos alimentos, por alimento.</summary>
        Task<IReadOnlyDictionary<int, IReadOnlyList<FoodServing>>> GetServingsAsync(IEnumerable<int> foodIds, CancellationToken cancellationToken = default);

        Task AddAsync(Food food, IReadOnlyList<FoodServing> servings, CancellationToken cancellationToken = default);

        /// <summary>Atualiza o alimento e substitui as medidas caseiras.</summary>
        Task<Food?> UpdateAsync(Food food, IReadOnlyList<FoodServing> servings, CancellationToken cancellationToken = default);

        Task InactivateAsync(int foodId, CancellationToken cancellationToken = default);
    }
}
