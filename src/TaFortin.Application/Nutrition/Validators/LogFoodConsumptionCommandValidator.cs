using FluentValidation;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.Commands.LogFoodConsumption;

namespace TaFortin.Application.Nutrition.Validators
{
    public class LogFoodConsumptionCommandValidator : AbstractValidator<LogFoodConsumptionCommand>
    {
        public const int MaximumItems = 30;

        private readonly IFoodRepository _foodRepository;

        public LogFoodConsumptionCommandValidator(IFoodRepository foodRepository)
        {
            _foodRepository = foodRepository;

            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");

            RuleFor(x => x.Date)
                .ValidNutritionDate();

            RuleFor(x => x.MealType)
                .IsInEnum()
                .WithMessage("A refeição informada é inválida.");

            RuleFor(x => x.Items)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Informe ao menos um alimento.")
                .Must(items => items.Count <= MaximumItems)
                .WithMessage($"Registre no máximo {MaximumItems} alimentos por vez.")
                .MustAsync(HaveExistingFoods)
                .WithMessage("Um ou mais alimentos informados não existem no catálogo.");

            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(x => x.FoodId)
                    .GreaterThan(0)
                    .WithMessage("O alimento informado é inválido.");

                item.RuleFor(x => x.Quantity)
                    .FoodQuantity();
            });
        }

        private async Task<bool> HaveExistingFoods(LogFoodConsumptionCommand command, List<LogFoodItemCommand> items, CancellationToken cancellationToken)
        {
            var foodIds = items.Select(item => item.FoodId).Where(id => id > 0).Distinct().ToList();
            if (foodIds.Count == 0)
            {
                return true;
            }

            var foods = await _foodRepository.GetByIdsAsync(foodIds, cancellationToken);
            return foodIds.All(id => foods.TryGetValue(id, out var food) && food.IsAvailableTo(command.UserId));
        }
    }
}
