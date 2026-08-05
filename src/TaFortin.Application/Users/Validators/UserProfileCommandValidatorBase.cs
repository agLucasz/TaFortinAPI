using FluentValidation;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Users.Commands;

namespace TaFortin.Application.Users.Validators
{
    public abstract class UserProfileCommandValidatorBase<T> : AbstractValidator<T> where T : IUserProfileCommand
    {
        private readonly IUserProfileRepository _userProfileRepository;

        protected UserProfileCommandValidatorBase(IUserProfileRepository userProfileRepository)
        {
            _userProfileRepository = userProfileRepository;

            RuleFor(x => x.Document)
                .NotEmpty()
                .Length(11)
                .MustAsync(BeUniqueDocument)
                .WithMessage("Já existe um usuário cadastrado com este documento.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .MaximumLength(11)
                .MustAsync(BeUniquePhoneNumber)
                .WithMessage("Já existe um usuário cadastrado com este número de telefone.");

            RuleFor(x => x.BirthDate)
                .NotEmpty()
                .LessThan(DateTime.Now)
                .WithMessage("A data de nascimento deve ser menor que a data atual.");

            RuleFor(x => x.Height)
                .GreaterThan(0)
                .WithMessage("A altura deve ser maior que zero.");

            RuleFor(x => x.CurrentWeight)
                .GreaterThan(0)
                .WithMessage("O peso atual deve ser maior que zero.");
        }

        // Create nao tem UserProfileId ainda; Update retorna o proprio id para nao colidir consigo mesmo na checagem de unicidade.
        protected abstract int? GetCurrentUserProfileId(T command);

        private async Task<bool> BeUniqueDocument(T command, string document, CancellationToken cancellationToken)
        {
            var existing = await _userProfileRepository.GetByDocumentAsync(document, cancellationToken);
            return existing is null || existing.UserProfileId == GetCurrentUserProfileId(command);
        }

        private async Task<bool> BeUniquePhoneNumber(T command, string phoneNumber, CancellationToken cancellationToken)
        {
            var existing = await _userProfileRepository.GetByPhoneNumberAsync(phoneNumber, cancellationToken);
            return existing is null || existing.UserProfileId == GetCurrentUserProfileId(command);
        }
    }
}
