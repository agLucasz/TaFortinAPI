using FluentValidation;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Users.Commands.UpdateUser;

namespace TaFortin.Application.Users.Validators
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        private readonly IUserRepository _userRepository;

        public UpdateUserCommandValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;

            RuleFor(x => x.UserId)
                .GreaterThan(0);

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MustAsync(BeUniqueEmail)
                .WithMessage("Já existe um usuário cadastrado com este email.");
        }

        private async Task<bool> BeUniqueEmail(
            UpdateUserCommand command,
            string email,
            CancellationToken cancellationToken)
        {
            var existingUser = await _userRepository.GetByEmailAsync(email, cancellationToken);
            return existingUser is null || existingUser.UserId == command.UserId;
        }
    }
}
