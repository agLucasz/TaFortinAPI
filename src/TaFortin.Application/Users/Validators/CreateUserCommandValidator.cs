using FluentValidation;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Users.Commands.CreateUser;

namespace TaFortin.Application.Users.Validators
{
    public class CreateUserCommandValidator : UserCommandValidatorBase<CreateUserCommand>
    {
        public CreateUserCommandValidator(
            IUserRepository userRepository,
            IEmailVerificationService emailVerificationService)
            : base(userRepository, emailVerificationService)
        {
            RuleFor(x => x.Password)
                .ValidPassword();
        }

        protected override int? GetCurrentUserId(CreateUserCommand command) => null;
    }
}
