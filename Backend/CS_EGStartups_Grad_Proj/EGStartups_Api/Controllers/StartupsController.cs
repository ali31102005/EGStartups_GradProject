using EGStartups_Application.Features.Startups.Commands.CreateStartup;
using EGStartups_Application.Features.Startups.Commands.UpdateMyStartup;
using EGStartups_Application.Features.Startups.Queries.GetMyStartup;
using EGStartups_Application.Features.Startups.Queries.GetStartups;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EGStartups_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StartupsController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create(
            [FromBody] CreateStartupCommand command,
            CancellationToken cancellationToken)
        {
            var startupId = await mediator.Send(command, cancellationToken);

            //return CreatedAtAction(
            //    nameof(GetById),
            //    new { id = startupId },
            //    startupId);

            return StatusCode(
                        StatusCodes.Status201Created,
                        startupId);
        }




        [HttpGet("me")]
        [ProducesResponseType(
    typeof(GetMyStartupResponse),
    StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMyStartup(
            CancellationToken cancellationToken)
        {
            var response = await mediator.Send(
                new GetMyStartupQuery(),
                cancellationToken);

            return Ok(response);
        }



        [HttpPut("me")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateMyStartup(
            [FromBody] UpdateMyStartupCommand command,
            CancellationToken cancellationToken)
        {
            await mediator.Send(command, cancellationToken);

            return NoContent();
        }





        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(GetStartupsResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(
            [FromQuery] GetStartupsQuery query,
            CancellationToken cancellationToken)
        {
            var response = await mediator.Send(query, cancellationToken);
            return Ok(response);
        }

    }




}
