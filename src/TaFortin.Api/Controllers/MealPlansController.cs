using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaFortin.Application.Nutrition.Commands.CreateMealPlan;
using TaFortin.Application.Nutrition.Commands.DeleteMealPlan;
using TaFortin.Application.Nutrition.Commands.UpdateMealPlan;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Queries.GetMealPlan;
using TaFortin.Application.Nutrition.Queries.GetSuggestedNutritionTargets;

namespace TaFortin.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MealPlansController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public MealPlansController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>Plano alimentar do usuário logado; 404 enquanto ele não montar a dieta.</summary>
        [HttpGet("me")]
        [ProducesResponseType(typeof(MealPlanDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MealPlanDto>> GetMine(CancellationToken cancellationToken)
        {
            var mealPlan = await _mediator.Send(new GetMealPlanQuery(GetUserId()), cancellationToken);
            return Ok(mealPlan);
        }

        [HttpPost("me")]
        [ProducesResponseType(typeof(MealPlanDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<MealPlanDto>> CreateMine(
            [FromBody] CreateMealPlanCommand command,
            CancellationToken cancellationToken)
        {
            command.UserId = GetUserId();

            var mealPlan = await _mediator.Send(command, cancellationToken);
            return Created("/api/mealplans/me", mealPlan);
        }

        [HttpPut("me")]
        [ProducesResponseType(typeof(MealPlanDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MealPlanDto>> UpdateMine(
            [FromBody] UpdateMealPlanCommand command,
            CancellationToken cancellationToken)
        {
            command.UserId = GetUserId();

            var mealPlan = await _mediator.Send(command, cancellationToken);
            return Ok(mealPlan);
        }

        /// <summary>Inativa o plano; os alimentos já registrados no diário continuam salvos.</summary>
        [HttpDelete("me")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteMine(CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteMealPlanCommand { UserId = GetUserId() }, cancellationToken);
            return NoContent();
        }

        /// <summary>Metas diárias sugeridas pelo perfil (peso, altura, idade, atividade e objetivo).</summary>
        [HttpGet("suggested-targets")]
        [ProducesResponseType(typeof(NutritionTargetsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<NutritionTargetsDto>> GetSuggestedTargets(CancellationToken cancellationToken)
        {
            var targets = await _mediator.Send(new GetSuggestedNutritionTargetsQuery(GetUserId()), cancellationToken);
            return Ok(targets);
        }
    }
}
