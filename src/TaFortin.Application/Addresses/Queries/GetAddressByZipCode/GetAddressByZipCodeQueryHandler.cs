using MediatR;
using TaFortin.Application.Addresses.DTOs;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;

namespace TaFortin.Application.Addresses.Queries.GetAddressByZipCode
{
    /// <summary>
    /// Consulta o endereço do CEP para o app preencher cidade, estado e bairro
    /// exatamente como a validação do perfil espera.
    /// </summary>
    public class GetAddressByZipCodeQueryHandler : IRequestHandler<GetAddressByZipCodeQuery, AddressDto>
    {
        private readonly IViaCepService _viaCepService;

        public GetAddressByZipCodeQueryHandler(IViaCepService viaCepService)
        {
            _viaCepService = viaCepService;
        }

        public async Task<AddressDto> Handle(GetAddressByZipCodeQuery request, CancellationToken cancellationToken)
        {
            var address = await _viaCepService.GetAddressByZipCodeAsync(request.ZipCode, cancellationToken);
            if (address is null)
            {
                throw new NotFoundException("CEP", request.ZipCode);
            }

            return new AddressDto
            {
                ZipCode = address.ZipCode,
                Street = address.Street,
                Neighborhood = address.Neighborhood,
                City = address.City,
                State = address.State
            };
        }
    }
}
