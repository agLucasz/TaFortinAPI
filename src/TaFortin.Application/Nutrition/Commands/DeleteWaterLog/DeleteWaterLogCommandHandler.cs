using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Nutrition.Commands.DeleteWaterLog
{
    public class DeleteWaterLogCommandHandler : IRequestHandler<DeleteWaterLogCommand>
    {
        private readonly IWaterLogRepository _waterLogRepository;

        public DeleteWaterLogCommandHandler(IWaterLogRepository waterLogRepository)
        {
            _waterLogRepository = waterLogRepository;
        }

        public async Task Handle(DeleteWaterLogCommand request, CancellationToken cancellationToken)
        {
            var existing = await _waterLogRepository.GetByIdAsync(request.WaterLogId, cancellationToken);

            if (existing is null || existing.UserId != request.UserId)
            {
                throw new NotFoundException(nameof(WaterLog), request.WaterLogId);
            }

            await _waterLogRepository.DeleteAsync(request.WaterLogId, cancellationToken);
        }
    }
}
