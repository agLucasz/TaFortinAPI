using System.IdentityModel.Tokens.Jwt;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaFortin.Application.Workouts.Commands.CreateWorkout;
using TaFortin.Application.Workouts.Commands.DeleteWorkout;
using TaFortin.Application.Workouts.Commands.UpdateWorkout;
using TaFortin.Application.Workouts.DTOs;
using TaFortin.Application.Workouts.Queries.GetWorkoutById;
using TaFortin.Application.Workouts.Queries.GetWorkoutsByUser;

namespace TaFortin.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WorkoutsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public WorkoutsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(WorkoutDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorkoutDto>> Create(
            [FromBody] CreateWorkoutCommand command,
            CancellationToken cancellationToken)
        {
            command.UserId = GetUserId();

            var workout = await _mediator.Send(command, cancellationToken);
            return Created($"/api/workouts/{workout.WorkoutId}", workout);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(WorkoutDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorkoutDto>> GetById(int id, CancellationToken cancellationToken)
        {
            var workout = await _mediator.Send(new GetWorkoutByIdQuery(id) { UserId = GetUserId() }, cancellationToken);
            return Ok(workout);
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<WorkoutDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<WorkoutDto>>> GetMine(CancellationToken cancellationToken)
        {
            var workouts = await _mediator.Send(new GetWorkoutsByUserQuery { UserId = GetUserId() }, cancellationToken);
            return Ok(workouts);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(WorkoutDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorkoutDto>> Update(
            int id,
            [FromBody] UpdateWorkoutCommand command,
            CancellationToken cancellationToken)
        {
            command.WorkoutId = id;
            command.UserId = GetUserId();

            var workout = await _mediator.Send(command, cancellationToken);
            return Ok(workout);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteWorkoutCommand { WorkoutId = id, UserId = GetUserId() }, cancellationToken);
            return NoContent();
        }

        private int GetUserId()
        {
            var subject = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            return int.Parse(subject!);
        }
    }
}
