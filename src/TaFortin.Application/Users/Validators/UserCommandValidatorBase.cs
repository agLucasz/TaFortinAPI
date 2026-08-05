using FluentValidation;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Users.Commands;

namespace TaFortin.Application.Users.Validators
{
    public abstract class UserCommandValidatorBase<T> : AbstractValidator<T> where T : IUserCommand
    {
        private readonly IUserRepository _userRepository;

        protected UserCommandValidatorBase(IUserRepository userRepository)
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
        }

        // Create nao tem UserId ainda; Update retorna o proprio id para nao colidir consigo mesmo na checagem de unicidade.
        protected abstract int? GetCurrentUserId(T command);

        private async Task<bool> BeUniqueEmail(T command, string email, CancellationToken cancellationToken)
        {
            var existing = await _userRepository.GetByEmailAsync(email, cancellationToken);
            return existing is null || existing.UserId == GetCurrentUserId(command);
        }
    }
}
