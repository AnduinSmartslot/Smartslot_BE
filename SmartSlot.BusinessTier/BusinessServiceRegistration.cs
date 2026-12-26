using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SmartSlot.BusinessTier.AI;
using SmartSlot.BusinessTier.Configuration;
using SmartSlot.BusinessTier.Services.Implements;
using SmartSlot.BusinessTier.Services.Interface;
using SmartSlot.BusinessTier.Utils;

namespace SmartSlot.BusinessTier
{
    public static class BusinessServiceRegistration
    {
        public static IServiceCollection AddBusinessServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<ScoringOptions>(
                configuration.GetSection(ScoringOptions.SectionName));
            services.Configure<JwtOptions>(
                configuration.GetSection(JwtOptions.SectionName));
            services.Configure<AuthOptions>(
                configuration.GetSection(AuthOptions.SectionName));
            services.Configure<LlmOptions>(
                configuration.GetSection(LlmOptions.SectionName));

            services.AddHttpContextAccessor();
            services.AddHttpClient<ILlmClient, OpenAiCompatibleLlmClient>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<LlmOptions>>().Value;
                var timeoutSeconds = options.TimeoutSeconds <= 0 ? 30 : options.TimeoutSeconds;
                client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
            });
            services.AddSingleton<JwtTokenGenerator>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ISkillService, SkillService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<IRequirementService, RequirementService>();
            services.AddScoped<TeamRecommendationService>();
            services.AddScoped<ITeamRecommendationService>(sp => sp.GetRequiredService<TeamRecommendationService>());
            services.AddScoped<IAssignmentService, AssignmentService>();
            services.AddScoped<IAIAssignmentExplanationService, AIAssignmentExplanationService>();

            return services;
        }
    }
}
