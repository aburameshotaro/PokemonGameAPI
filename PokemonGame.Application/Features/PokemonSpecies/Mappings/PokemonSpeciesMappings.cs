using AutoMapper;
using PokemonGame.Application.Features.Pokemons.DTOs;
using PokemonGame.Application.Features.PokemonSpecies.DTOs;
using PokemonGame.Application.Features.Types.DTOs;
using PokemonGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.PokemonSpecies.Mappings
{
    public class PokemonSpeciesMappings : Profile
    {
        public PokemonSpeciesMappings()
        {
            CreateMap<Domain.Entities.PokemonSpecies, PokemonSpeciesDto>();
            CreateMap<Domain.Entities.PokemonSpecies, PokemonSpeciesDetailsDto>()
                .ForMember(
                    dest => dest.Evolutions,
                    opt => opt.MapFrom(src =>
                    src.EvolvesFrom))
                .ForMember(
                    dest => dest.LevelUpMoves,
                    opt => opt.MapFrom(src => src.LevelUpAttacks.OrderBy(x => x.Level)))
                .ForMember(
                    dest => dest.TmMoves,
                    opt => opt.MapFrom(src => src.TmAttacks.OrderBy(x => x.AttackId)));
        }
    }
}
