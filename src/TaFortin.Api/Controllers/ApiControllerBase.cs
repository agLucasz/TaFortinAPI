using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;

namespace TaFortin.Api.Controllers
{
    public abstract class ApiControllerBase : ControllerBase
    {
        protected int GetUserId()
        {
            var subject = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            return int.Parse(subject!);
        }
    }
}
