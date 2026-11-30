using Microsoft.EntityFrameworkCore;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;
using TaFortin.Shared.Extensions;

namespace TaFortin.Infrastructure.Persistence.Repositories
{
    public class FoodRepository : IFoodRepository
    {
        private readonly ApplicationDbContext _context;

        public FoodRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<Food>> SearchAsync(string? search, int take, CancellationToken cancellationToken = default)
        {
            var query = _context.Foods
                .AsNoTracking()
                .Where(f => f.Active);

            // SearchName já está em maiúsculas e sem acentos; cada palavra precisa aparecer no nome.
            var words = search
                .NormalizeForComparison()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (var word in words)
            {
                query = query.Where(f => f.SearchName.Contains(word));
            }

            return await query
                .OrderBy(f => f.Name)
                .Take(take)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyDictionary<int, Food>> GetByIdsAsync(IEnumerable<int> foodIds, CancellationToken cancellationToken = default)
        {
            var ids = foodIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                return new Dictionary<int, Food>();
            }

            return await _context.Foods
                .AsNoTracking()
                .Where(f => ids.Contains(f.FoodId))
                .ToDictionaryAsync(f => f.FoodId, cancellationToken);
        }
    }
}
