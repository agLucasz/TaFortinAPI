using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Nutrition.Commands.DeleteMealPlan
{
    public class DeleteMealPlanCommandHandler : IRequestHandler<DeleteMealPlanCommand>
    {
        private readonly IMealPlanRepository _mealPlanRepository;

        public DeleteMealPlanCommandHandler(IMealPlanRepository mealPlanRepository)
        {
            _mealPlanRepository = mealPlanRepository;
        }

        public async Task Handle(DeleteMealPlanCommand request, CancellationToken cancellationToken)
        {
            var existing = await _mealPlanRepository.GetActiveByUserAsync(request.UserId, cancellationToken);

            if (existing is null)
            {
                throw new NotFoundException(nameof(MealPlan), request.UserId);
            }

            await _mealPlanRepository.InactivateAsync(existing.Value.MealPlan.MealPlanId, cancellationToken);
        }
    }
}
