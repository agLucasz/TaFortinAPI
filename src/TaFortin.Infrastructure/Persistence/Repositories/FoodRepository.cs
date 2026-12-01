using Microsoft.EntityFrameworkCore;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;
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

        public async Task<IReadOnlyList<Food>> SearchAsync(int userId, string? search, bool onlyMine, int take, CancellationToken cancellationToken = default)
        {
            var query = _context.Foods
                .AsNoTracking()
                .Where(f => f.Active && (onlyMine ? f.UserId == userId : f.UserId == null || f.UserId == userId));

            // SearchName já está em maiúsculas e sem acentos; cada palavra precisa aparecer no nome.
            var words = search
                .NormalizeForComparison()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (var word in words)
            {
                query = query.Where(f => f.SearchName.Contains(word));
            }

            // Os alimentos do usuário aparecem primeiro: são os que ele mais usa.
            return await query
                .OrderByDescending(f => f.UserId != null)
                .ThenBy(f => f.Name)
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

        public Task<Food?> GetByExternalIdAsync(FoodSource source, string externalId, CancellationToken cancellationToken = default)
        {
            return _context.Foods
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Source == source && f.ExternalId == externalId, cancellationToken);
        }

        public async Task<IReadOnlyDictionary<int, IReadOnlyList<FoodServing>>> GetServingsAsync(IEnumerable<int> foodIds, CancellationToken cancellationToken = default)
        {
            var ids = foodIds.Distinct().ToList();

            if (ids.Count == 0)
            {
                return new Dictionary<int, IReadOnlyList<FoodServing>>();
            }

            var servings = await _context.FoodServings
                .AsNoTracking()
                .Where(s => ids.Contains(s.FoodId))
                .OrderBy(s => s.Quantity)
                .ToListAsync(cancellationToken);

            return servings
                .GroupBy(s => s.FoodId)
                .ToDictionary(g => g.Key, g => (IReadOnlyList<FoodServing>)g.ToList());
        }

        public async Task AddAsync(Food food, IReadOnlyList<FoodServing> servings, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            await _context.Foods.AddAsync(food, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            foreach (var serving in servings)
            {
                serving.FoodId = food.FoodId;
                await _context.FoodServings.AddAsync(serving, cancellationToken);
            }
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<Food?> UpdateAsync(Food food, IReadOnlyList<FoodServing> servings, CancellationToken cancellationToken = default)
        {
            var existing = await _context.Foods.FirstOrDefaultAsync(f => f.FoodId == food.FoodId && f.Active, cancellationToken);

            if (existing is null)
            {
                return null;
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            existing.Name = food.Name;
            existing.SearchName = food.SearchName;
            existing.Calories = food.Calories;
            existing.Protein = food.Protein;
            existing.Carbohydrates = food.Carbohydrates;
            existing.Fat = food.Fat;

            var oldServings = await _context.FoodServings
                .Where(s => s.FoodId == existing.FoodId)
                .ToListAsync(cancellationToken);

            _context.FoodServings.RemoveRange(oldServings);
            await _context.SaveChangesAsync(cancellationToken);

            foreach (var serving in servings)
            {
                serving.FoodId = existing.FoodId;
                await _context.FoodServings.AddAsync(serving, cancellationToken);
            }
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return existing;
        }

        public async Task InactivateAsync(int foodId, CancellationToken cancellationToken = default)
        {
            var food = await _context.Foods.FirstOrDefaultAsync(f => f.FoodId == foodId, cancellationToken);

            if (food is null)
            {
                return;
            }

            food.Active = false;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
