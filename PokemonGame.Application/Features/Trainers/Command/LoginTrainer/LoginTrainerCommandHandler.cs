using PokemonGame.Application.Abstractions;
using PokemonGame.Application.Abstractions.Authentication;
using PokemonGame.Domain.Interfaces;
using PokemonGame.Domain.Interfaces.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonGame.Application.Features.Trainers.Command.LoginTrainer
{
    public sealed class LoginTrainerCommandHandler : ICommandHandler<LoginTrainerCommand, string>
    {
        private readonly ITrainerRepository _trainerRepository;

        private readonly IPasswordHasher _passwordHasher;

        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public LoginTrainerCommandHandler(
            ITrainerRepository trainerRepository,
            IPasswordHasher passwordHasher,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _trainerRepository = trainerRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<string> Handle(LoginTrainerCommand command, CancellationToken cancellationToken)
        {
            var trainer = await _trainerRepository.GetByUsernameAsync(command.Username);

            if (trainer is null)
            {
                throw new UnauthorizedAccessException(
                    "Invalid username or password.");
            }

            var isValid =
                _passwordHasher.Verify(
                    command.Password,
                    trainer.PasswordHash);

            if (!isValid)
            {
                throw new UnauthorizedAccessException(
                    "Invalid username or password.");
            }

            return _jwtTokenGenerator.GenerateToken(
                trainer.Id,
                trainer.Username,
                trainer.IsAdmin);
        }
    }
}
