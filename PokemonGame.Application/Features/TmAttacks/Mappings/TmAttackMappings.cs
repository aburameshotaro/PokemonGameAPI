using AutoMapper;
using PokemonGame.Application.Features.Attacks.DTOs;
using PokemonGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.TmAttacks.Mappings
{
    public class TmAttackMappings : Profile
    {
        public TmAttackMappings() 
        {
            CreateMap<TmAttack, AttackDto>()
                .ForMember(
                    dest => dest.Id,
                    opt => opt.MapFrom(src => src.Attack.Id))
                .ForMember(
                    dest => dest.Name,
                    opt => opt.MapFrom(src => src.Attack.Name))
                .ForMember(
                    dest => dest.Power,
                    opt => opt.MapFrom(src => src.Attack.Power))
                .ForMember(
                    dest => dest.Accuracy,
                    opt => opt.MapFrom(src => src.Attack.Accuracy))
                .ForMember(
                    dest => dest.DamageClass,
                    opt => opt.MapFrom(src => src.Attack.DamageClass));
                    }
    }
}
