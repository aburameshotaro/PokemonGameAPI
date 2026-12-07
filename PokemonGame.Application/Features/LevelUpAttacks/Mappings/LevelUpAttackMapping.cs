using AutoMapper;
using PokemonGame.Application.Features.LevelUpAttacks.DTOs;
using PokemonGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.LevelUpAttacks.Mappings
{
    public class LevelUpAttackMapping : Profile
    {
        public LevelUpAttackMapping() 
        {
            CreateMap<LevelUpAttack, LevelUpAttackDto>()
            .ForMember(
                dest => dest.AttackId,
                opt => opt.MapFrom(src => src.Attack.Id))
            .ForMember(
                dest => dest.Name,
                opt => opt.MapFrom(src => src.Attack.Name));
        }
    }
}
