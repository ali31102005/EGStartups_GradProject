using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Application.Common.Interfaces.Persistence;
using EGStartups_Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EGStartups_Application.Features.Startups.Commands.CreateStartup
{
    public sealed class CreateStartupCommandHandler(
    IStartupRepository startupRepository,
    ICurrentUserService currentUserService)
    : IRequestHandler<CreateStartupCommand, Guid>
    {
        public async Task<Guid> Handle(
            CreateStartupCommand request,
            CancellationToken cancellationToken)
        {
            var ownerUserId = currentUserService.UserId;

            // Ensure the owner doesn't already have a Dokana.
            var alreadyExists = await startupRepository.ExistsByOwnerIdAsync(
                ownerUserId,
                cancellationToken);

            if (alreadyExists)
            {
                throw new InvalidOperationException(
                    "You already have a Dokana.");
            }

            // Generate a unique slug.
            var slug = GenerateSlug(request.Name);

            var baseSlug = slug;
            var suffix = 2;

            while (await startupRepository.SlugExistsAsync(
                       slug,
                       cancellationToken))
            {
                slug = $"{baseSlug}-{suffix++}";
            }

            // Create the Dokana.
            var startup = new Startup
            {
                Id = Guid.NewGuid(),
                OwnerUserId = ownerUserId,
                Name = request.Name.Trim(),
                Slug = slug,
                Description = request.Description?.Trim(),
                Location = request.Location?.Trim(),
                Phone = request.Phone?.Trim(),
                Email = request.Email?.Trim(),
                LaunchDate = request.LaunchDate,
                Status = StartupStatus.Active
            };

            await startupRepository.AddAsync(
                startup,
                cancellationToken);

            await startupRepository.SaveChangesAsync(
                cancellationToken);

            return startup.Id;
        }

        private static string GenerateSlug(string name)
        {
            var slug = name.Trim().ToLowerInvariant();
            var result = new System.Text.StringBuilder();
            var previousWasSeparator = false;

            foreach (var character in slug)
            {
                if (char.IsLetterOrDigit(character))
                {
                    result.Append(character);
                    previousWasSeparator = false;
                }
                else if (!previousWasSeparator && result.Length > 0)
                {
                    result.Append('-');
                    previousWasSeparator = true;
                }
            }

            return result.ToString().Trim('-');
        }
    }
}
