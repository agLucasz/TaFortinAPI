using FluentValidation;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Users.Commands.CreateUser;

namespace TaFortin.Application.Users.Validators
{
    public class CreateUserCommandValidator : UserCommandValidatorBase<CreateUserCommand>
    {
        public CreateUserCommandValidator(IUserRepository userRepository)
            : base(userRepository)
        {
            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(6);
        }

        protected override int? GetCurrentUserId(CreateUserCommand command) => null;
    }
}
