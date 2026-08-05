using TaFortin.Application.Common.Models;

namespace TaFortin.Application.Common.Interfaces
{
    public interface IViaCepService
    {
        Task<ViaCepAddress?> GetAddressByZipCodeAsync(string zipCode, CancellationToken cancellationToken = default);
    }
}
