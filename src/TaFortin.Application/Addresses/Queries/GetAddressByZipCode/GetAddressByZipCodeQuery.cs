using MediatR;
using TaFortin.Application.Addresses.DTOs;

namespace TaFortin.Application.Addresses.Queries.GetAddressByZipCode
{
    public class GetAddressByZipCodeQuery : IRequest<AddressDto>
    {
        public string ZipCode { get; set; }

        public GetAddressByZipCodeQuery(string zipCode)
        {
            ZipCode = zipCode;
        }
    }
}
