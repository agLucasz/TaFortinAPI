using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Queries.SearchFoods;

namespace TaFortin.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FoodsController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public FoodsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>Catálogo de alimentos (valores por 100 g), com busca sem diferenciar acentos.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<FoodDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<FoodDto>>> Search(
            [FromQuery] string? search,
            [FromQuery] int take = 50,
            CancellationToken cancellationToken = default)
        {
            var foods = await _mediator.Send(new SearchFoodsQuery { Search = search, Take = take }, cancellationToken);
            return Ok(foods);
        }
    }
}
