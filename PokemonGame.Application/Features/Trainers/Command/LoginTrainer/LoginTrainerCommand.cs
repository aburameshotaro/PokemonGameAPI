using PokemonGame.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.Trainers.Command.LoginTrainer
{
    public sealed record LoginTrainerCommand(string Username, string Password) : ICommand<string>;
}
