using EGStartups_Application.Features.Authentication.Contracts;
using EGStartups_Application.Features.Authentication.ConfirmEmail;
using EGStartups_Application.Features.Authentication.Login;
using EGStartups_Application.Features.Authentication.Logout;
using EGStartups_Application.Features.Authentication.Refresh;
using EGStartups_Application.Features.Authentication.Register;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace EGStartups_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IMediator mediator) : ControllerBase
    {



        [HttpPost("register")]
        [EnableRateLimiting("auth-register")]
        [ProducesResponseType(typeof(RegistrationResponse), StatusCodes.Status202Accepted)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register(
      [FromBody] RegisterUserCommand command,
      CancellationToken cancellationToken)
        {
            var response = await mediator.Send(command, cancellationToken);
            return Accepted(response);
        }

        [AllowAnonymous]
        [HttpGet("confirm-email")]
        [EnableRateLimiting("auth-confirm")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult ConfirmEmailPage(
            [FromQuery] Guid userId,
            [FromQuery] string token)
        {
            Response.Headers["Referrer-Policy"] = "no-referrer";
            Response.Headers["X-Content-Type-Options"] = "nosniff";

            var payload = JsonSerializer.Serialize(new { userId, token });
            var html = $$"""
                <!doctype html>
                <html lang="en">
                <head>
                    <meta charset="utf-8">
                    <meta name="viewport" content="width=device-width, initial-scale=1">
                    <title>Confirm your email</title>
                </head>
                <body>
                    <h1>Confirm your email</h1>
                    <p>Select the button below to confirm this email address.</p>
                    <button id="confirm-email" type="button">Confirm email</button>
                    <p id="status" role="status"></p>
                    <script>
                        const payload = {{payload}};
                        history.replaceState(null, "", location.pathname);
                        const button = document.getElementById("confirm-email");
                        const status = document.getElementById("status");
                        button.addEventListener("click", async () => {
                            button.disabled = true;
                            status.textContent = "Confirming...";
                            try {
                                const response = await fetch("/api/Auth/confirm-email", {
                                    method: "POST",
                                    headers: { "Content-Type": "application/json" },
                                    body: JSON.stringify(payload)
                                });
                                const result = await response.json();
                                if (!response.ok) {
                                    throw new Error(result.detail || "The confirmation link is invalid or expired.");
                                }
                                status.textContent = result.message;
                            } catch (error) {
                                status.textContent = error instanceof Error
                                    ? error.message
                                    : "Email confirmation failed.";
                                button.disabled = false;
                            }
                        });
                    </script>
                </body>
                </html>
                """;

            return Content(html, "text/html; charset=utf-8");
        }

        [AllowAnonymous]
        [HttpPost("confirm-email")]
        [EnableRateLimiting("auth-confirm")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ConfirmEmail(
            [FromBody] ConfirmEmailCommand command,
            CancellationToken cancellationToken)
        {
            var confirmed = await mediator.Send(command, cancellationToken);
            if (!confirmed)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Email confirmation failed.",
                    Detail = "The confirmation link is invalid or expired."
                });
            }

            return Ok(new { message = "Email confirmed. You can now sign in." });
        }

        [HttpGet("lol")]
        [Authorize]
        public async Task lol()
        {

        }






        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(
        [FromBody] LoginCommand command,
        CancellationToken cancellationToken)
        {
            var response = await mediator.Send(command, cancellationToken);

            return Ok(response);
        }

        [HttpPost("refresh")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Refresh(
            [FromBody] RefreshTokenCommand command,
            CancellationToken cancellationToken)
        {
            var response = await mediator.Send(command, cancellationToken);

            return Ok(response);
        }

        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Logout(
            [FromBody] LogoutCommand command,
            CancellationToken cancellationToken)
        {
            await mediator.Send(command, cancellationToken);

            return NoContent();
        }



    }
}
