namespace TaFortin.Application.Common.Interfaces
{
    public interface IEmailVerificationService
    {
        Task<bool> DomainExistsAsync(string email, CancellationToken cancellationToken = default);
    }
}
