using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Mappings;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Nutrition.Commands.LogFoodConsumption
{
    public class LogFoodConsumptionCommandHandler : IRequestHandler<LogFoodConsumptionCommand, IEnumerable<FoodLogDto>>
    {
        private readonly IFoodLogRepository _foodLogRepository;
        private readonly IFoodRepository _foodRepository;
        private readonly IUserRepository _userRepository;

        public LogFoodConsumptionCommandHandler(
            IFoodLogRepository foodLogRepository,
            IFoodRepository foodRepository,
            IUserRepository userRepository)
        {
            _foodLogRepository = foodLogRepository;
            _foodRepository = foodRepository;
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<FoodLogDto>> Handle(LogFoodConsumptionCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);

            if (user is null)
            {
                throw new NotFoundException(nameof(User), request.UserId);
            }

            var foodLogs = request.Items.Select(item => new FoodLog
            {
                UserId = request.UserId,
                FoodId = item.FoodId,
                MealType = request.MealType,
                Quantity = item.Quantity,
                Date = request.Date
            }).ToList();

            await _foodLogRepository.AddRangeAsync(foodLogs, cancellationToken);

            var foods = await _foodRepository.GetByIdsAsync(foodLogs.Select(log => log.FoodId).Distinct(), cancellationToken);

            return foodLogs.Select(log => log.ToDto(foods)).ToList();
        }
    }
}
