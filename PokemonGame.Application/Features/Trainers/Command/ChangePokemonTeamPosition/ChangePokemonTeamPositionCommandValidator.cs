using FluentValidation;
using PokemonGame.Application.Features.Trainers.Command.CreateTrainer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.Trainers.Command.ChangePokemonTeamPosition
{
    public sealed class ChangePokemonTeamPositionCommandValidator : AbstractValidator<ChangePokemonTeamPositionCommand>
    {
        public ChangePokemonTeamPositionCommandValidator()
        {
            RuleFor(x => x.Position)
                .InclusiveBetween(1, 6);
        }
    }
}
