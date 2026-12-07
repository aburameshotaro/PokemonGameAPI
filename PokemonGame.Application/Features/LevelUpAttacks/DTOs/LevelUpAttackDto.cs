using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.LevelUpAttacks.DTOs
{
    public sealed class LevelUpAttackDto
    {
        public int Level { get; init; }

        public int AttackId { get; init; }

        public string Name { get; init; } = string.Empty;
    }
}
