using PokemonGame.Application.Abstractions;
using PokemonGame.Application.Common.Pagination;
using PokemonGame.Application.Features.PokemonSpecies.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.PokemonSpecies.Queries.GetPokemonSpecies
{
    public sealed record GetPokemonSpeciesQuery(
    string? Name,
    int? TypeId,
    bool? IsStarter,
    int Page = 1,
    int PageSize = 20)
    : IQuery<PagedResult<PokemonSpeciesDto>>;
}
