using FluentValidation;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Users.Commands;
using TaFortin.Shared.Extensions;

namespace TaFortin.Application.Users.Validators
{
    public abstract class UserProfileCommandValidatorBase<T> : AbstractValidator<T> where T : IUserProfileCommand
    {
        private const int ZipCodeLength = 8;

        private readonly IUserProfileRepository _userProfileRepository;
        private readonly IViaCepService _viaCepService;

        protected UserProfileCommandValidatorBase(
            IUserProfileRepository userProfileRepository,
            IViaCepService viaCepService)
        {
            _userProfileRepository = userProfileRepository;
            _viaCepService = viaCepService;

            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .MustAsync(HaveNoOtherProfile)
                .WithMessage("Este usuário já possui um perfil cadastrado.");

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

            RuleFor(x => x.ZipCode)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("O CEP é obrigatório.")
                .Must(HaveValidZipCodeFormat)
                .WithMessage("O CEP deve conter 8 dígitos numéricos.");

            RuleFor(x => x.Address)
                .NotEmpty()
                .WithMessage("O endereço é obrigatório.")
                .MaximumLength(200);

            RuleFor(x => x.Neighborhood)
                .NotEmpty()
                .WithMessage("O bairro é obrigatório.")
                .MaximumLength(100);

            RuleFor(x => x.City)
                .NotEmpty()
                .WithMessage("A cidade é obrigatória.")
                .MaximumLength(100);

            RuleFor(x => x.State)
                .NotEmpty()
                .WithMessage("O estado é obrigatório.")
                .MaximumLength(50);

            RuleFor(x => x.Gender)
                .IsInEnum()
                .WithMessage("Selecione o gênero.");

            RuleFor(x => x.ActivityLevel)
                .IsInEnum()
                .WithMessage("Selecione o nível de atividade.");

            RuleFor(x => x.Goal)
                .IsInEnum()
                .WithMessage("Selecione o objetivo.");

            RuleFor(x => x)
                .CustomAsync(ValidateAddressAsync)
                .When(x => HaveValidZipCodeFormat(x.ZipCode));
        }

        protected abstract int? GetCurrentUserProfileId(T command);

        private static bool HaveValidZipCodeFormat(string? zipCode)
        {
            return zipCode.OnlyDigits().Length == ZipCodeLength;
        }

        private async Task ValidateAddressAsync(T command, ValidationContext<T> context, CancellationToken cancellationToken)
        {
            var address = await _viaCepService.GetAddressByZipCodeAsync(command.ZipCode, cancellationToken);

            if (address is null)
            {
                context.AddFailure(
                    nameof(IUserProfileCommand.ZipCode),
                    "O CEP informado não foi encontrado na base dos Correios.");

                return;
            }

            if (!string.IsNullOrWhiteSpace(command.City) && !command.City.EqualsNormalized(address.City))
            {
                context.AddFailure(
                    nameof(IUserProfileCommand.City),
                    $"A cidade informada não corresponde ao CEP {command.ZipCode}. Esperado: '{address.City}'.");
            }

            if (!string.IsNullOrWhiteSpace(command.State)
                && !command.State.EqualsNormalized(address.State)
                && !command.State.EqualsNormalized(address.StateName))
            {
                context.AddFailure(
                    nameof(IUserProfileCommand.State),
                    $"O estado informado não corresponde ao CEP {command.ZipCode}. Esperado: '{address.State}'.");
            }

            if (!string.IsNullOrWhiteSpace(command.Neighborhood)
                && !string.IsNullOrWhiteSpace(address.Neighborhood)
                && !command.Neighborhood.EqualsNormalized(address.Neighborhood))
            {
                context.AddFailure(
                    nameof(IUserProfileCommand.Neighborhood),
                    $"O bairro informado não corresponde ao CEP {command.ZipCode}. Esperado: '{address.Neighborhood}'.");
            }
        }

        private async Task<bool> HaveNoOtherProfile(T command, int userId, CancellationToken cancellationToken)
        {
            var existing = await _userProfileRepository.GetByUserIdAsync(userId, cancellationToken);
            return existing is null || existing.UserProfileId == GetCurrentUserProfileId(command);
        }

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
