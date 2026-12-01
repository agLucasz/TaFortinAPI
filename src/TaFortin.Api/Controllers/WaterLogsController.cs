using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaFortin.Application.Nutrition.Commands.DeleteWaterLog;
using TaFortin.Application.Nutrition.Commands.LogWater;
using TaFortin.Application.Nutrition.DTOs;

namespace TaFortin.Api.Controllers
{
    /// <summary>Água bebida no dia; o total e a meta vêm no resumo de <c>api/foodlogs/daily</c>.</summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WaterLogsController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public WaterLogsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(WaterLogDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<WaterLogDto>> Create(
            [FromBody] LogWaterCommand command,
            CancellationToken cancellationToken)
        {
            command.UserId = GetUserId();

            var waterLog = await _mediator.Send(command, cancellationToken);
            return Created($"/api/foodlogs/daily?date={waterLog.Date:yyyy-MM-dd}", waterLog);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteWaterLogCommand { WaterLogId = id, UserId = GetUserId() }, cancellationToken);
            return NoContent();
        }
    }
}
