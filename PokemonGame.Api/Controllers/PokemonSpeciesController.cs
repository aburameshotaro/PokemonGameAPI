using MediatR;
using Microsoft.AspNetCore.Mvc;
using PokemonGame.Application.Features.PokemonSpecies.Queries.GetPokemonSpecies;
using PokemonGame.Application.Features.PokemonSpecies.Queries.GetPokemonSpeciesById;

namespace PokemonGame.Api.Controllers
{
    [ApiController]
    [Route("api/pokemonspecies")]
    public class PokemonSpeciesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PokemonSpeciesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? name,
            [FromQuery] int? typeId,
            [FromQuery] bool? isStarter,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var result =
                await _mediator.Send(
                    new GetPokemonSpeciesQuery(
                        name,
                        typeId,
                        isStarter,
                        page,
                        pageSize));

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result =
                await _mediator.Send(
                    new GetPokemonSpeciesByIdQuery(
                        id));

            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }
    }
}
