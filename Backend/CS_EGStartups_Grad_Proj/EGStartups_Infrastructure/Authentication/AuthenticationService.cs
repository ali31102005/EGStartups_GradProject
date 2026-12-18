using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Application.Features.Authentication.Contracts;
using EGStartups_Domain.Constants;
using EGStartups_Persistence.Data;
using EGStartups_Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EGStartups_Infrastructure.Authentication
{
    public class AuthenticationService(SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext dbContext,
        IJwtTokenGenerator jwtTokenGenerator,
        IRefreshTokenGenerator refreshTokenGenerator,
        IOptions<JwtOptions> jwtOptions)
        : IAuthenticationService
    {
        



        private readonly JwtOptions _jwtOptions = jwtOptions.Value;

        public async Task<AuthResponse> RegisterAsync(
            RegisterUserRequest request,
            CancellationToken cancellationToken)
        {
            await using var transaction =
                await dbContext.Database.BeginTransactionAsync(cancellationToken);

            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                //DisplayName = request.DisplayName
            };

            var result = await userManager.CreateAsync(
                user,
                request.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    result.Errors.Select(error => error.Description));

                throw new InvalidOperationException(errors);
            }
            var roleResult = await userManager.AddToRoleAsync(
                user,
                RoleNames.Customer);

            var response = await GenerateAuthResponseAsync(
                user,
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return response;
        }

        public async Task<AuthResponse> LoginAsync(
            LoginRequest request,
            CancellationToken cancellationToken)
        {
            var user = await userManager.FindByEmailAsync(request.Email);

            if (user is null)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            var result = await signInManager.CheckPasswordSignInAsync(
                user,
                request.Password,
                lockoutOnFailure: true);

            //if (result.IsLockedOut)
            //{
            //    throw new UnauthorizedAccessException(
            //        "Your account is locked. Please try again later or contact support.");
            //}
            
            if (!result.Succeeded)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            //if (!user.EmailConfirmed)
            //{
            //    throw new UnauthorizedAccessException(
            //        "Please confirm your email before logging in..");
            //}

            //user.LastLogin = DateTime.UtcNow;
            //await userManager.UpdateAsync(user);

            return await GenerateAuthResponseAsync(
                user,
                cancellationToken);
        }

        public async Task<AuthResponse> RefreshAsync(
            RefreshTokenRequest request,
            CancellationToken cancellationToken)
        {
            var tokenHash = refreshTokenGenerator.Hash(request.RefreshToken);

            await using var transaction =
                await dbContext.Database.BeginTransactionAsync(cancellationToken);

            var storedToken = await dbContext.RefreshTokens
                .SingleOrDefaultAsync(
                    token => token.TokenHash == tokenHash,
                    cancellationToken);

            if (storedToken is null || !storedToken.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "Invalid or expired refresh token.");
            }

            var now = DateTimeOffset.UtcNow;

            // Atomically revoke the old token.
            var affectedRows = await dbContext.RefreshTokens
                .Where(token =>
                    token.Id == storedToken.Id &&
                    token.RevokedAt == null &&
                    token.ExpiresAt > now)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        token => token.RevokedAt,
                        now),
                    cancellationToken);

            if (affectedRows != 1)
            {
                throw new UnauthorizedAccessException(
                    "Invalid or expired refresh token.");
            }

            var user = await userManager.FindByIdAsync(
                storedToken.UserId.ToString());

            if (user is null)
            {
                throw new UnauthorizedAccessException(
                    "Invalid or expired refresh token.");
            }

            var response = await GenerateAuthResponseAsync(
                user,
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return response;
        }

        public async Task LogoutAsync(
            LogoutRequest request,
            CancellationToken cancellationToken)
        {
            var tokenHash = refreshTokenGenerator.Hash(request.RefreshToken);

            var now = DateTimeOffset.UtcNow;

            await dbContext.RefreshTokens
                .Where(token =>
                    token.TokenHash == tokenHash &&
                    token.RevokedAt == null)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        token => token.RevokedAt,
                        now),
                    cancellationToken);
        }

        private async Task<AuthResponse> GenerateAuthResponseAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            var roles = await userManager.GetRolesAsync(user);

            //var accessToken = jwtTokenGenerator.GenerateAccessToken(
            //    user,
            //    roles);

            //var refreshToken = refreshTokenGenerator.Generate();

            //var now = DateTimeOffset.UtcNow;

            //var accessTokenExpiresAt = now.AddMinutes(
            //    _jwtOptions.AccessTokenExpirationMinutes);

            //var refreshTokenExpiresAt = now.AddDays(
            //    _jwtOptions.RefreshTokenExpirationDays);


            var generatedAccessToken = 
                jwtTokenGenerator.GenerateAccessToken(user, roles);

            var refreshToken = refreshTokenGenerator.Generate();

            var now = DateTimeOffset.UtcNow;

            var refreshTokenExpiresAt = now.AddDays(
                _jwtOptions.RefreshTokenExpirationDays);

            var refreshTokenEntity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TokenHash = refreshToken.TokenHash,
                CreatedAt = now,
                ExpiresAt = refreshTokenExpiresAt
            };

            dbContext.RefreshTokens.Add(refreshTokenEntity);

            await dbContext.SaveChangesAsync(cancellationToken);

            return new AuthResponse(
                user.Id,
                user.Email!,
                //user.DisplayName,
                roles.ToArray(),
                generatedAccessToken.Token,
                generatedAccessToken.ExpiresAt,
                refreshToken.Token,
                refreshTokenExpiresAt);
        }

    }




}
