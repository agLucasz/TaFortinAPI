using Microsoft.EntityFrameworkCore;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Repositories
{
    public class MealPlanRepository : IMealPlanRepository
    {
        private readonly ApplicationDbContext _context;

        public MealPlanRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(
            MealPlan mealPlan,
            IReadOnlyList<(Meal Meal, IReadOnlyList<MealItem> Items)> meals,
            CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            await _context.MealPlans.AddAsync(mealPlan, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            await AddMealsAsync(mealPlan.MealPlanId, meals, cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<MealPlan?> UpdateAsync(
            MealPlan mealPlan,
            IReadOnlyList<(Meal Meal, IReadOnlyList<MealItem> Items)> meals,
            CancellationToken cancellationToken = default)
        {
            var existing = await _context.MealPlans.FirstOrDefaultAsync(m => m.MealPlanId == mealPlan.MealPlanId && m.Active, cancellationToken);

            if (existing is null)
            {
                return null;
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            existing.Name = mealPlan.Name;
            existing.CalorieTarget = mealPlan.CalorieTarget;
            existing.ProteinTarget = mealPlan.ProteinTarget;
            existing.CarbohydrateTarget = mealPlan.CarbohydrateTarget;
            existing.FatTarget = mealPlan.FatTarget;
            existing.WaterTarget = mealPlan.WaterTarget;

            var oldMeals = await _context.Meals
                .Where(m => m.MealPlanId == existing.MealPlanId)
                .ToListAsync(cancellationToken);

            var oldMealIds = oldMeals.Select(m => m.MealId).ToList();

            var oldItems = await _context.MealItems
                .Where(i => oldMealIds.Contains(i.MealId))
                .ToListAsync(cancellationToken);

            _context.MealItems.RemoveRange(oldItems);
            _context.Meals.RemoveRange(oldMeals);
            await _context.SaveChangesAsync(cancellationToken);

            await AddMealsAsync(existing.MealPlanId, meals, cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return existing;
        }

        public async Task InactivateAsync(int mealPlanId, CancellationToken cancellationToken = default)
        {
            var mealPlan = await _context.MealPlans.FirstOrDefaultAsync(m => m.MealPlanId == mealPlanId, cancellationToken);

            if (mealPlan is null)
            {
                return;
            }

            mealPlan.Active = false;

            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<(MealPlan MealPlan, IReadOnlyList<(Meal Meal, IReadOnlyList<MealItem> Items)> Meals)?> GetActiveByUserAsync(
            int userId,
            CancellationToken cancellationToken = default)
        {
            var mealPlan = await _context.MealPlans
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.UserId == userId && m.Active, cancellationToken);

            if (mealPlan is null)
            {
                return null;
            }

            var meals = await _context.Meals
                .AsNoTracking()
                .Where(m => m.MealPlanId == mealPlan.MealPlanId)
                .OrderBy(m => m.MealType)
                .ToListAsync(cancellationToken);

            var mealIds = meals.Select(m => m.MealId).ToList();

            var items = await _context.MealItems
                .AsNoTracking()
                .Where(i => mealIds.Contains(i.MealId))
                .OrderBy(i => i.MealItemId)
                .ToListAsync(cancellationToken);

            var itemsByMeal = items
                .GroupBy(i => i.MealId)
                .ToDictionary(g => g.Key, g => (IReadOnlyList<MealItem>)g.ToList());

            var mealTrees = meals
                .Select(meal => (
                    Meal: meal,
                    Items: itemsByMeal.TryGetValue(meal.MealId, out var mealItems)
                        ? mealItems
                        : (IReadOnlyList<MealItem>)Array.Empty<MealItem>()))
                .ToList();

            return (mealPlan, mealTrees);
        }

        private async Task AddMealsAsync(
            int mealPlanId,
            IReadOnlyList<(Meal Meal, IReadOnlyList<MealItem> Items)> meals,
            CancellationToken cancellationToken)
        {
            foreach (var (meal, _) in meals)
            {
                meal.MealPlanId = mealPlanId;
                await _context.Meals.AddAsync(meal, cancellationToken);
            }
            await _context.SaveChangesAsync(cancellationToken);

            foreach (var (meal, items) in meals)
            {
                foreach (var item in items)
                {
                    item.MealId = meal.MealId;
                    await _context.MealItems.AddAsync(item, cancellationToken);
                }
            }
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
