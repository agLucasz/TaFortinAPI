using FluentValidation;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Users.Commands.CreateUser;

namespace TaFortin.Application.Users.Validators
{
    public class CreateUserCommandValidator : UserCommandValidatorBase<CreateUserCommand>
    {
        private const int PasswordMinimumLength = 8;

        public CreateUserCommandValidator(
            IUserRepository userRepository,
            IEmailVerificationService emailVerificationService)
            : base(userRepository, emailVerificationService)
        {
            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("A senha é obrigatória.")
                .MinimumLength(PasswordMinimumLength)
                .WithMessage($"A senha deve conter no mínimo {PasswordMinimumLength} caracteres.")
                .Matches("[A-Z]")
                .WithMessage("A senha deve conter ao menos uma letra maiúscula.")
                .Matches("[0-9]")
                .WithMessage("A senha deve conter ao menos um número.")
                .Matches("[^a-zA-Z0-9]")
                .WithMessage("A senha deve conter ao menos um caractere especial.");
        }

        protected override int? GetCurrentUserId(CreateUserCommand command) => null;
    }
}
