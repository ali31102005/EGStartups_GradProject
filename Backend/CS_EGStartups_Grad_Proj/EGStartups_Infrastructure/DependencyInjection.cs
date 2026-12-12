using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Infrastructure.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EGStartups_Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<JwtOptions>(
                configuration.GetSection(JwtOptions.SectionName));
            services.Configure<EmailConfirmationOptions>(
                configuration.GetSection(EmailConfirmationOptions.SectionName));
            services.Configure<SmtpOptions>(
                configuration.GetSection(SmtpOptions.SectionName));

            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddScoped<IRefreshTokenGenerator, RefreshTokenGenerator>();
            services.AddScoped<IEmailSender, SmtpEmailSender>();
            services.AddScoped<IEmailOutbox, EmailOutboxQueue>();
            services.AddScoped<
                IAuthenticationService,
                AuthenticationService>();

            return services;
        }
    }
}
