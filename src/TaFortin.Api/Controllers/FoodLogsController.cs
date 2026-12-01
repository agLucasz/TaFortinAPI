using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaFortin.Application.Nutrition.Commands.CopyFoodLogs;
using TaFortin.Application.Nutrition.Commands.DeleteFoodLog;
using TaFortin.Application.Nutrition.Commands.LogFoodConsumption;
using TaFortin.Application.Nutrition.Commands.UpdateFoodLog;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Queries.GetDailyNutritionSummary;
using TaFortin.Application.Nutrition.Queries.GetNutritionHistory;

namespace TaFortin.Api.Controllers
{
    /// <summary>Diário alimentar: o que o usuário comeu em cada refeição do dia.</summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FoodLogsController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public FoodLogsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>Resumo do dia (data local do app, <c>yyyy-MM-dd</c>): metas, consumo e refeições.</summary>
        [HttpGet("daily")]
        [ProducesResponseType(typeof(DailyNutritionSummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<DailyNutritionSummaryDto>> GetDaily(
            [FromQuery] DateOnly date,
            CancellationToken cancellationToken)
        {
            var summary = await _mediator.Send(
                new GetDailyNutritionSummaryQuery { UserId = GetUserId(), Date = date },
                cancellationToken);

            return Ok(summary);
        }

        [HttpPost]
        [ProducesResponseType(typeof(IEnumerable<FoodLogDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<FoodLogDto>>> Create(
            [FromBody] LogFoodConsumptionCommand command,
            CancellationToken cancellationToken)
        {
            command.UserId = GetUserId();

            var foodLogs = await _mediator.Send(command, cancellationToken);
            return Created($"/api/foodlogs/daily?date={command.Date:yyyy-MM-dd}", foodLogs);
        }

        /// <summary>Consumo por dia no período (até 92 dias), com médias e dias dentro da meta.</summary>
        [HttpGet("history")]
        [ProducesResponseType(typeof(NutritionHistoryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<NutritionHistoryDto>> GetHistory(
            [FromQuery] DateOnly from,
            [FromQuery] DateOnly to,
            CancellationToken cancellationToken)
        {
            var history = await _mediator.Send(
                new GetNutritionHistoryQuery { UserId = GetUserId(), From = from, To = to },
                cancellationToken);

            return Ok(history);
        }

        /// <summary>Corrige a quantidade ou move o registro para outra refeição.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(FoodLogDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<FoodLogDto>> Update(
            int id,
            [FromBody] UpdateFoodLogCommand command,
            CancellationToken cancellationToken)
        {
            command.FoodLogId = id;
            command.UserId = GetUserId();

            var foodLog = await _mediator.Send(command, cancellationToken);
            return Ok(foodLog);
        }

        /// <summary>Repete em outro dia uma refeição (ou o dia inteiro) já registrada.</summary>
        [HttpPost("copy")]
        [ProducesResponseType(typeof(IEnumerable<FoodLogDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<FoodLogDto>>> Copy(
            [FromBody] CopyFoodLogsCommand command,
            CancellationToken cancellationToken)
        {
            command.UserId = GetUserId();

            var foodLogs = await _mediator.Send(command, cancellationToken);
            return Ok(foodLogs);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteFoodLogCommand { FoodLogId = id, UserId = GetUserId() }, cancellationToken);
            return NoContent();
        }
    }
}
