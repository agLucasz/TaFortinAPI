using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaFortin.Application.Nutrition.Commands.CreateFood;
using TaFortin.Application.Nutrition.Commands.DeleteFood;
using TaFortin.Application.Nutrition.Commands.ImportExternalFood;
using TaFortin.Application.Nutrition.Commands.UpdateFood;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Queries.SearchExternalFoods;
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

        /// <summary>Catálogo (valores por 100 g) com os alimentos do usuário primeiro; busca sem diferenciar acentos.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<FoodDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<FoodDto>>> Search(
            [FromQuery] string? search,
            [FromQuery] bool onlyMine = false,
            [FromQuery] int take = 50,
            CancellationToken cancellationToken = default)
        {
            var foods = await _mediator.Send(
                new SearchFoodsQuery { UserId = GetUserId(), Search = search, OnlyMine = onlyMine, Take = take },
                cancellationToken);

            return Ok(foods);
        }

        /// <summary>Cadastra um alimento visível só para o usuário logado.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(FoodDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<FoodDto>> Create(
            [FromBody] CreateFoodCommand command,
            CancellationToken cancellationToken)
        {
            command.UserId = GetUserId();

            var food = await _mediator.Send(command, cancellationToken);
            return Created($"/api/foods/{food.FoodId}", food);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(FoodDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<FoodDto>> Update(
            int id,
            [FromBody] UpdateFoodCommand command,
            CancellationToken cancellationToken)
        {
            command.FoodId = id;
            command.UserId = GetUserId();

            var food = await _mediator.Send(command, cancellationToken);
            return Ok(food);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteFoodCommand { FoodId = id, UserId = GetUserId() }, cancellationToken);
            return NoContent();
        }

        /// <summary>Busca produtos industrializados no Open Food Facts (ainda não importados).</summary>
        [HttpGet("external")]
        [ProducesResponseType(typeof(IEnumerable<ExternalFoodDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<IEnumerable<ExternalFoodDto>>> SearchExternal(
            [FromQuery] string search,
            CancellationToken cancellationToken)
        {
            var foods = await _mediator.Send(new SearchExternalFoodsQuery { Search = search ?? string.Empty }, cancellationToken);
            return Ok(foods);
        }

        /// <summary>Importa um produto do Open Food Facts pelo código de barras e o devolve como alimento do catálogo.</summary>
        [HttpPost("external/{barcode}")]
        [ProducesResponseType(typeof(FoodDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<FoodDto>> ImportExternal(string barcode, CancellationToken cancellationToken)
        {
            var food = await _mediator.Send(
                new ImportExternalFoodCommand { UserId = GetUserId(), Barcode = barcode },
                cancellationToken);

            return Ok(food);
        }
    }
}
