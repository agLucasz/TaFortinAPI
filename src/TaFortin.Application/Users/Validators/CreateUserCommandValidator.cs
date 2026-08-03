using FluentValidation;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Users.Commands.CreateUser;

namespace TaFortin.Application.Users.Validators
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        private readonly IUserRepository _userRepository;

        public CreateUserCommandValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MustAsync(BeUniqueEmail)
                .WithMessage("Já existe um usuário cadastrado com este email.");

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(6);
        }

        private async Task<bool> BeUniqueEmail(string email, CancellationToken cancellationToken)
        {
            var existingUser = await _userRepository.GetByEmailAsync(email, cancellationToken);
            return existingUser is null;
        }
    }
}
