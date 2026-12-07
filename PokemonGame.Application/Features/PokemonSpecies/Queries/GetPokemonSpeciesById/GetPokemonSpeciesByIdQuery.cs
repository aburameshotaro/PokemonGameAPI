using PokemonGame.Application.Abstractions;
using PokemonGame.Application.Features.PokemonSpecies.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.PokemonSpecies.Queries.GetPokemonSpeciesById
{
    public sealed record GetPokemonSpeciesByIdQuery(
    int PokemonSpeciesId)
    : IQuery<PokemonSpeciesDetailsDto?>;
}
