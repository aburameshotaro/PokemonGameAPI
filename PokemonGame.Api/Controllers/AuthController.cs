using MediatR;
using Microsoft.AspNetCore.Mvc;
using PokemonGame.Api.Contracts.Trainers;
using PokemonGame.Application.Features.Trainers.Command.LoginTrainer;

namespace PokemonGame.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginRequest request)
        {
            var token =
                await _mediator.Send(
                    new LoginTrainerCommand(
                        request.Username,
                        request.Password));

            return Ok(new
            {
                Token = token
            });
        }
    }
}
