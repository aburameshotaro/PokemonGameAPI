using AutoMapper;
using PokemonGame.Application.Features.Attacks.DTOs;
using PokemonGame.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.Attacks.Mappings
{
    public class AttackMappings : Profile
    {
        public AttackMappings() 
        {
            CreateMap<Attack, AttackDto>();
        }
    }
}
