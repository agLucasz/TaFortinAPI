using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaFortin.Application.Exercises.DTOs;
using TaFortin.Application.Exercises.Queries.GetExercises;
using TaFortin.Domain.Enums;

namespace TaFortin.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExercisesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ExercisesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ExerciseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ExerciseDto>>> GetAll(
         [FromQuery] MuscleGroup? muscleGroup,
         CancellationToken cancellationToken)
        {
            var exercises = await _mediator.Send(new GetExercisesQuery { MuscleGroup = muscleGroup }, cancellationToken);
            return Ok(exercises);
        }
    }
}
