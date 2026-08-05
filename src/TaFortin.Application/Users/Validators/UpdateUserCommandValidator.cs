using FluentValidation;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Users.Commands.UpdateUser;

namespace TaFortin.Application.Users.Validators
{
    public class UpdateUserCommandValidator : UserCommandValidatorBase<UpdateUserCommand>
    {
        public UpdateUserCommandValidator(
            IUserRepository userRepository,
            IEmailVerificationService emailVerificationService)
            : base(userRepository, emailVerificationService)
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0);
        }

        protected override int? GetCurrentUserId(UpdateUserCommand command) => command.UserId;
    }
}
