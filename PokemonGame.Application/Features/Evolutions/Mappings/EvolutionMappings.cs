using AutoMapper;
using PokemonGame.Application.Features.Evolutions.DTOs;
using PokemonGame.Application.Features.PokemonSpecies.DTOs;
using PokemonGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.Evolutions.Mappings
{
    public class EvolutionMappings : Profile
    {
        public EvolutionMappings()
        {
            CreateMap<Evolution, EvolutionDto>()
                .ForMember(
                    dest => dest.SpeciesId,
                    opt => opt.MapFrom(src =>
                        src.ToPokemonSpeciesId))
                .ForMember(
                    dest => dest.Name,
                    opt => opt.MapFrom(src =>
                        src.ToPokemonSpecies.Name));
                    }
    }
}
