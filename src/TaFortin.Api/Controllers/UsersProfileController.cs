using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaFortin.Application.Users.Commands.CreateUserProfile;
using TaFortin.Application.Users.Commands.DeleteUserProfile;
using TaFortin.Application.Users.Commands.UpdateUserProfile;
using TaFortin.Application.Users.DTOs;
using TaFortin.Application.Users.Queries.GetUserProfileById;
using TaFortin.Application.Users.Queries.GetUserProfileByUserId;
using TaFortin.Application.Users.Queries.GetUsersProfile;

namespace TaFortin.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersProfileController : ApiControllerBase
    {
        private readonly IMediator _mediator;
        public UsersProfileController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>Perfil do usuário logado; 404 enquanto ele não completar o cadastro.</summary>
        [HttpGet("me")]
        [Authorize]
        [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserProfileDto>> GetMine(CancellationToken cancellationToken)
        {
            var userProfile = await _mediator.Send(new GetUserProfileByUserIdQuery(GetUserId()), cancellationToken);
            return Ok(userProfile);
        }

        [HttpPost("me")]
        [Authorize]
        [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<UserProfileDto>> CreateMine(
            [FromBody] CreateUserProfileCommand command,
            CancellationToken cancellationToken)
        {
            command.UserId = GetUserId();

            var userProfile = await _mediator.Send(command, cancellationToken);
            return Created("/api/usersprofile/me", userProfile);
        }

        [HttpPut("me")]
        [Authorize]
        [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserProfileDto>> UpdateMine(
            [FromBody] UpdateUserProfileCommand command,
            CancellationToken cancellationToken)
        {
            var userId = GetUserId();
            var current = await _mediator.Send(new GetUserProfileByUserIdQuery(userId), cancellationToken);

            command.UserProfileId = current.UserProfileId;
            command.UserId = userId;

            var userProfile = await _mediator.Send(command, cancellationToken);
            return Ok(userProfile);
        }

        [HttpPost]
        [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status201Created)]
        public async Task<ActionResult<UserProfileDto>> Create(
            [FromBody] CreateUserProfileCommand command,
            CancellationToken cancellationToken)
        {
            var userProfile = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = userProfile.UserProfileId }, userProfile);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserProfileDto>> GetById(int id, CancellationToken cancellationToken)
        {
            var userProfile = await _mediator.Send(new GetUserProfileByIdQuery(id), cancellationToken);
            return Ok(userProfile);
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<UserProfileDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<UserProfileDto>>> GetAll(CancellationToken cancellationToken)
        {
            var userProfiles = await _mediator.Send(new GetUsersProfileQuery(), cancellationToken);
            return Ok(userProfiles);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UserProfileDto>> Update(
            int id,
            [FromBody] UpdateUserProfileCommand command,
            CancellationToken cancellationToken)
        {
            command.UserProfileId = id;
            var userProfile = await _mediator.Send(command, cancellationToken);
            return Ok(userProfile);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteUserProfileCommand { UserProfileId = id }, cancellationToken);
            return NoContent();
        }
    }
}
