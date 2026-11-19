using FluentValidation;
using TaFortin.Application.Addresses.Queries.GetAddressByZipCode;
using TaFortin.Shared.Extensions;

namespace TaFortin.Application.Addresses.Validators
{
    public class GetAddressByZipCodeQueryValidator : AbstractValidator<GetAddressByZipCodeQuery>
    {
        private const int ZipCodeLength = 8;

        public GetAddressByZipCodeQueryValidator()
        {
            RuleFor(x => x.ZipCode)
                .Must(zipCode => zipCode.OnlyDigits().Length == ZipCodeLength)
                .WithMessage("O CEP deve conter 8 dígitos numéricos.");
        }
    }
}
