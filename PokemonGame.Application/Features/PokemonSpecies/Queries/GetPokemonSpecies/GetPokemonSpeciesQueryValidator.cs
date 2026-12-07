using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.PokemonSpecies.Queries.GetPokemonSpecies
{
    public sealed class GetPokemonSpeciesQueryValidator
    : AbstractValidator<GetPokemonSpeciesQuery>
    {
        public GetPokemonSpeciesQueryValidator()
        {
            RuleFor(x => x.Page)
                .GreaterThan(0);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100);
        }
    }
}
