using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Mappings;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Nutrition.Commands.CreateMealPlan
{
    public class CreateMealPlanCommandHandler : IRequestHandler<CreateMealPlanCommand, MealPlanDto>
    {
        private readonly IMealPlanRepository _mealPlanRepository;
        private readonly IFoodRepository _foodRepository;
        private readonly IUserRepository _userRepository;

        public CreateMealPlanCommandHandler(
            IMealPlanRepository mealPlanRepository,
            IFoodRepository foodRepository,
            IUserRepository userRepository)
        {
            _mealPlanRepository = mealPlanRepository;
            _foodRepository = foodRepository;
            _userRepository = userRepository;
        }

        public async Task<MealPlanDto> Handle(CreateMealPlanCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);

            if (user is null)
            {
                throw new NotFoundException(nameof(User), request.UserId);
            }

            var mealPlan = new MealPlan
            {
                UserId = request.UserId,
                Name = request.Name.Trim(),
                CalorieTarget = request.CalorieTarget,
                ProteinTarget = request.ProteinTarget,
                CarbohydrateTarget = request.CarbohydrateTarget,
                FatTarget = request.FatTarget,
                WaterTarget = request.WaterTarget
            };

            var meals = request.ToMeals();

            await _mealPlanRepository.CreateAsync(mealPlan, meals, cancellationToken);

            var foods = await _foodRepository.GetByIdsAsync(request.FoodIds(), cancellationToken);

            return mealPlan.ToDto(meals, foods);
        }
    }
}
