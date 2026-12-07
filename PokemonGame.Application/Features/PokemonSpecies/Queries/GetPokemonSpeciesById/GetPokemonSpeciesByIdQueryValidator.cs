using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.PokemonSpecies.Queries.GetPokemonSpeciesById
{
    public sealed class GetPokemonSpeciesByIdQueryValidator
    : AbstractValidator<GetPokemonSpeciesByIdQuery>
    {
        public GetPokemonSpeciesByIdQueryValidator()
        {
            RuleFor(x => x.PokemonSpeciesId)
                .GreaterThan(0);
        }
    }
}
