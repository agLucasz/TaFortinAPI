using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaFortin.Application.Addresses.DTOs;
using TaFortin.Application.Addresses.Queries.GetAddressByZipCode;

namespace TaFortin.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AddressesController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public AddressesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>Endereço do CEP (ViaCEP), usado para preencher o cadastro do perfil.</summary>
        [HttpGet("{zipCode}")]
        [ProducesResponseType(typeof(AddressDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<AddressDto>> GetByZipCode(string zipCode, CancellationToken cancellationToken)
        {
            var address = await _mediator.Send(new GetAddressByZipCodeQuery(zipCode), cancellationToken);
            return Ok(address);
        }
    }
}
