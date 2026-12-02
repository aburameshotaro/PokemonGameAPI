using FluentValidation;
using PokemonGame.Application.Features.Trainers.Command.CreateTrainer;
using PokemonGame.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.Trainers.Commands.CreateTrainer;


public sealed class CreateTrainerCommandValidator : AbstractValidator<CreateTrainerCommand>
    {
        public CreateTrainerCommandValidator(ITrainerRepository trainerRepository, IPokemonSpeciesRepository speciesRepository)
        {
            RuleFor(x => x.Username)
                .NotEmpty()
                .MaximumLength(20);

            RuleFor(x => x.Username)
                .MustAsync(async (username, ct) =>
                (await trainerRepository.GetByUsernameAsync(username) is null))
                .WithMessage("Username already in use.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Email)
                .MustAsync(async (email, ct) =>
                !(await trainerRepository.ExistsByEmailAsync(email)))
                .WithMessage("Email already in use.");

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8);

            RuleFor(x => x.StarterSpeciesId)
                .GreaterThan(0);

            RuleFor(x => x.StarterSpeciesId)
                .MustAsync(async (id, ct) =>
                {
                    var species =
                        await speciesRepository
                            .GetByIdAsync(id);

                    return species?.IsStarter == true;
                })
                .WithMessage(
                    "Selected species is not a starter.");
    }
    }

