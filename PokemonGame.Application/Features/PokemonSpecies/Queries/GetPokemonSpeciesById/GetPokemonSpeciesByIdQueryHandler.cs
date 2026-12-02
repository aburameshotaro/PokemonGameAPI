using AutoMapper;
using PokemonGame.Application.Abstractions;
using PokemonGame.Application.Features.Evolutions.DTOs;
using PokemonGame.Application.Features.PokemonSpecies.DTOs;
using PokemonGame.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.PokemonSpecies.Queries.GetPokemonSpeciesById
{
    public sealed class GetPokemonSpeciesByIdQueryHandler
    : IQueryHandler<
        GetPokemonSpeciesByIdQuery,
        PokemonSpeciesDetailsDto?>
    {
        private readonly IPokemonSpeciesRepository
            _repository;

        private readonly IMapper _mapper;

        public GetPokemonSpeciesByIdQueryHandler(
            IPokemonSpeciesRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PokemonSpeciesDetailsDto?>
            Handle(
                GetPokemonSpeciesByIdQuery request,
                CancellationToken cancellationToken)
        {
            var species = await _repository.GetByIdDetailedAsync(request.PokemonSpeciesId);

            if (species is null)
            {
                return null;
            }

            return _mapper.Map<
                PokemonSpeciesDetailsDto>(
                species);
        }
    }
}
