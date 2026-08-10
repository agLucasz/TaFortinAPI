using TaFortin.Application.Common.Models;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Common.Interfaces
{
    public interface IJwtTokenGenerator
    {
        AccessToken GenerateAccessToken(User user);
    }
}
