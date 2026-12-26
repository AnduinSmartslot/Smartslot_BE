using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartSlot.DataTier.Abstractions;
using SmartSlot.DataTier.Configuration;
using SmartSlot.DataTier.Interceptors;
using SmartSlot.DataTier.Models;
using SmartSlot.DataTier.Repository.Implement;
using SmartSlot.DataTier.Repository.Interfaces;
using SmartSlot.DataTier.Time;

namespace SmartSlot.DataTier
{
    public static class DataServiceRegistration
    {
        public static IServiceCollection AddDataServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.Configure<AppClockOptions>(
                configuration.GetSection(AppClockOptions.SectionName));

            services.AddSingleton<IClock, AppClock>();
            services.AddSingleton<AuditTimestampSaveChangesInterceptor>();

            services.AddDbContext<AppDbContext>((serviceProvider, options) =>
            {
                options.UseSqlServer(connectionString);
                options.AddInterceptors(
                    serviceProvider.GetRequiredService<AuditTimestampSaveChangesInterceptor>());
            });

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
