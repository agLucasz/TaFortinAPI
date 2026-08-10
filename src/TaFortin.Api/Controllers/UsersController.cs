using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaFortin.Application.Users.Commands.ChangePassword;
using TaFortin.Application.Users.Commands.CreateUser;
using TaFortin.Application.Users.Commands.DeleteUser;
using TaFortin.Application.Users.Commands.UpdateUser;
using TaFortin.Application.Users.DTOs;
using TaFortin.Application.Users.Queries.GetUserById;
using TaFortin.Application.Users.Queries.GetUsers;

namespace TaFortin.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
        public async Task<ActionResult<UserDto>> Create(
            [FromBody] CreateUserCommand command,
            CancellationToken cancellationToken)
        {
            var user = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = user.UserId }, user);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserDto>> GetById(int id, CancellationToken cancellationToken)
        {
            var user = await _mediator.Send(new GetUserByIdQuery(id), cancellationToken);
            return Ok(user);
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<UserDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll(CancellationToken cancellationToken)
        {
            var users = await _mediator.Send(new GetUsersQuery(), cancellationToken);
            return Ok(users);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserDto>> Update(
            int id,
            [FromBody] UpdateUserCommand command,
            CancellationToken cancellationToken)
        {
            command.UserId = id;
            var user = await _mediator.Send(command, cancellationToken);
            return Ok(user);
        }

        [HttpPut("{id:int}/password")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ChangePassword(
            int id,
            [FromBody] ChangePasswordCommand command,
            CancellationToken cancellationToken)
        {
            command.UserId = id;
            await _mediator.Send(command, cancellationToken);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteUserCommand { UserId = id }, cancellationToken);
            return NoContent();
        }
    }
}
