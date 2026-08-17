using System.IdentityModel.Tokens.Jwt;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaFortin.Application.Workouts.Commands.AddWorkoutSet;
using TaFortin.Application.Workouts.Commands.FinishWorkoutSession;
using TaFortin.Application.Workouts.Commands.StartWorkoutSession;
using TaFortin.Application.Workouts.DTOs;
using TaFortin.Application.Workouts.Queries.GetWorkoutSessionById;
using TaFortin.Application.Workouts.Queries.GetWorkoutSessionsByUser;

namespace TaFortin.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WorkoutSessionsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public WorkoutSessionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(WorkoutSessionDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorkoutSessionDto>> Start(
            [FromBody] StartWorkoutSessionCommand command,
            CancellationToken cancellationToken)
        {
            command.UserId = GetUserId();

            var session = await _mediator.Send(command, cancellationToken);
            return Created($"/api/workoutsessions/{session.WorkoutSessionId}", session);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(WorkoutSessionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorkoutSessionDto>> GetById(int id, CancellationToken cancellationToken)
        {
            var session = await _mediator.Send(new GetWorkoutSessionByIdQuery(id) { UserId = GetUserId() }, cancellationToken);
            return Ok(session);
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<WorkoutSessionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<WorkoutSessionDto>>> GetMine(CancellationToken cancellationToken)
        {
            var sessions = await _mediator.Send(new GetWorkoutSessionsByUserQuery { UserId = GetUserId() }, cancellationToken);
            return Ok(sessions);
        }

        [HttpPost("{id:int}/sets")]
        [ProducesResponseType(typeof(WorkoutSessionSetDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorkoutSessionSetDto>> AddSet(
            int id,
            [FromBody] AddWorkoutSetCommand command,
            CancellationToken cancellationToken)
        {
            command.WorkoutSessionId = id;
            command.UserId = GetUserId();

            var set = await _mediator.Send(command, cancellationToken);
            return Created($"/api/workoutsessions/{id}/sets/{set.WorkoutSessionSetId}", set);
        }

        [HttpPost("{id:int}/finish")]
        [ProducesResponseType(typeof(WorkoutSessionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<WorkoutSessionDto>> Finish(int id, CancellationToken cancellationToken)
        {
            var session = await _mediator.Send(
                new FinishWorkoutSessionCommand { WorkoutSessionId = id, UserId = GetUserId() },
                cancellationToken);

            return Ok(session);
        }

        private int GetUserId()
        {
            var subject = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            return int.Parse(subject!);
        }
    }
}
