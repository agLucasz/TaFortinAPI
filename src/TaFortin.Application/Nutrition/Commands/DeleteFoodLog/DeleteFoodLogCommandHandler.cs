using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Nutrition.Commands.DeleteFoodLog
{
    public class DeleteFoodLogCommandHandler : IRequestHandler<DeleteFoodLogCommand>
    {
        private readonly IFoodLogRepository _foodLogRepository;

        public DeleteFoodLogCommandHandler(IFoodLogRepository foodLogRepository)
        {
            _foodLogRepository = foodLogRepository;
        }

        public async Task Handle(DeleteFoodLogCommand request, CancellationToken cancellationToken)
        {
            var existing = await _foodLogRepository.GetByIdAsync(request.FoodLogId, cancellationToken);

            if (existing is null || existing.UserId != request.UserId)
            {
                throw new NotFoundException(nameof(FoodLog), request.FoodLogId);
            }

            await _foodLogRepository.DeleteAsync(request.FoodLogId, cancellationToken);
        }
    }
}
