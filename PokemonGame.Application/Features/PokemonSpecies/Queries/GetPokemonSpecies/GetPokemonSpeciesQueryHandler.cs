using AutoMapper;
using AutoMapper.QueryableExtensions;
using PokemonGame.Application.Abstractions;
using PokemonGame.Application.Common.Pagination;
using PokemonGame.Application.Features.PokemonSpecies.DTOs;
using PokemonGame.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.PokemonSpecies.Queries.GetPokemonSpecies
{
    public sealed class GetPokemonSpeciesQueryHandler
    : IQueryHandler<GetPokemonSpeciesQuery, PagedResult<PokemonSpeciesDto>>
    {
        private readonly IPokemonSpeciesRepository _repository;

        private readonly IMapper _mapper;

        public GetPokemonSpeciesQueryHandler(
            IPokemonSpeciesRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PagedResult<PokemonSpeciesDto>>
            Handle(
                GetPokemonSpeciesQuery request,
                CancellationToken cancellationToken)
        {
            var query = _repository.GetQueryable();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                query = query.Where(x =>
                    x.Name.Contains(
                        request.Name));
            }

            if (request.TypeId.HasValue)
            {
                query = query.Where(x =>
                    x.Type1Id == request.TypeId ||
                    x.Type2Id == request.TypeId);
            }

            if (request.IsStarter.HasValue)
            {
                query = query.Where(x =>
                    x.IsStarter ==
                    request.IsStarter.Value);
            }

            var totalCount = query.Count();

            var items = query
                    .OrderBy(x => x.Id)
                    .Skip(
                        (request.Page - 1) *
                        request.PageSize)
                    .Take(request.PageSize)
                    .ProjectTo<PokemonSpeciesDto>(
                        _mapper.ConfigurationProvider)
                    .ToList();

            return new PagedResult<PokemonSpeciesDto>
            {
                Items = items,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
