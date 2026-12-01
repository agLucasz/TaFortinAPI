using FluentValidation;
using TaFortin.Application.Nutrition.Commands.DeleteWaterLog;

namespace TaFortin.Application.Nutrition.Validators
{
    public class DeleteWaterLogCommandValidator : AbstractValidator<DeleteWaterLogCommand>
    {
        public DeleteWaterLogCommandValidator()
        {
            RuleFor(x => x.WaterLogId)
                .GreaterThan(0)
                .WithMessage("O registro informado é inválido.");

            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");
        }
    }
}
