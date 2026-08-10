using FluentValidation;
using TaFortin.Application.Users.Commands.ChangePassword;

namespace TaFortin.Application.Users.Validators
{
    public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
    {
        public ChangePasswordCommandValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0);

            RuleFor(x => x.CurrentPassword)
                .NotEmpty()
                .WithMessage("A senha atual é obrigatória.");

            RuleFor(x => x.NewPassword)
                .ValidPassword()
                .NotEqual(x => x.CurrentPassword)
                .WithMessage("A nova senha deve ser diferente da senha atual.");
        }
    }
}
