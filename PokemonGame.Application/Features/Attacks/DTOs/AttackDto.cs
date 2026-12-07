using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.Attacks.DTOs
{
    public sealed class AttackDto
    {
        public int Id { get; init; }

        public string Name { get; init; } = string.Empty;

        public int? Power { get; init; }

        public int Accuracy { get; init; }

        public string DamageClass { get; init; } = string.Empty;
    }
}
