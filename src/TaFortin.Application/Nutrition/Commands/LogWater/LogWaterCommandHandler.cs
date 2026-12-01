using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Mappings;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Nutrition.Commands.LogWater
{
    public class LogWaterCommandHandler : IRequestHandler<LogWaterCommand, WaterLogDto>
    {
        private readonly IWaterLogRepository _waterLogRepository;
        private readonly IUserRepository _userRepository;

        public LogWaterCommandHandler(IWaterLogRepository waterLogRepository, IUserRepository userRepository)
        {
            _waterLogRepository = waterLogRepository;
            _userRepository = userRepository;
        }

        public async Task<WaterLogDto> Handle(LogWaterCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);

            if (user is null)
            {
                throw new NotFoundException(nameof(User), request.UserId);
            }

            var waterLog = new WaterLog
            {
                UserId = request.UserId,
                Amount = request.Amount,
                Date = request.Date
            };

            await _waterLogRepository.AddAsync(waterLog, cancellationToken);

            return waterLog.ToDto();
        }
    }
}
