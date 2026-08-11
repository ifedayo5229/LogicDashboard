using LogicDashboardApi.Core.Interfaces.Managers;
using LogicDashboardApi.Core.Interfaces.Repositories;
using LogicDashboardApi.Core.Interfaces.Services;
using LogicDashboardApi.Core.Managers;
using LogicDashboardApi.Core.Models;
using LogicDashboardApi.Data;
using LogicDashboardApi.Data.Repositories;
using LogicDashboardApi.Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http;

namespace LogicDashboardApi.Infrastructure.Configuration
{
    public static class ServicesConfiguration
    {
        public static void AppServicesConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient();
            services.AddHttpClient<IHttpService>("http", c => { })
                .ConfigurePrimaryHttpMessageHandler(h =>
                {
                    var handler = new HttpClientHandler();
                    handler.ClientCertificateOptions = ClientCertificateOption.Manual;
                    handler.ServerCertificateCustomValidationCallback = (httpRequestMessage, cert, cetChain, policyErrors) => { return true; };
                    return handler;
                });
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            // Config
            services.AddSingleton(configuration.GetSection(nameof(AppUrl)).Get<AppUrl>());
            services.AddSingleton(configuration.GetSection(nameof(MailConfiguration)).Get<MailConfiguration>());
            services.AddScoped<IDapperContext, DapperContext>();
            services.AddSingleton(configuration.GetSection(nameof(UtilityConfig)).Get<UtilityConfig>());

            // Services
            services.AddScoped(typeof(ILoggerService<>), typeof(LoggerService<>));
            services.AddSingleton<IHttpService, HttpService>();
            services.AddSingleton<IHttpContextService, HttpContextService>();
            services.AddScoped<IUtilityService, UtilityService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IJWTService, JWTService>();

            // Managers
            services.AddScoped<IUnitManager, UnitManager>();
            services.AddScoped<IFunctionManager, FunctionManager>();
            services.AddScoped<ILocationManager, LocationManager>();
            services.AddScoped<IRoleManager, RoleManager>();
            services.AddScoped<IPermissionManager, PermissionManager>();
            services.AddScoped<IRolePermissionManager, RolePermissionManager>();
            services.AddScoped<IUserRoleManager, UserRoleManager>();
            services.AddScoped<IAccountManager, AccountManager>();
            services.AddScoped<IUserManager, UserManager>();
            services.AddScoped<IEmailManager, EmailManager>();

            // Repositories
            services.AddScoped<IFunctionRepository, FunctionRepository>();
            services.AddScoped<ILocationRepository, LocationRepository>();
            services.AddScoped<IUnitRepository, UnitRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IPermissionRepository, PermissionRepository>();
            services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
            services.AddScoped<IUserRoleRepository, UserRoleRepository>();
            services.AddScoped<IEmailLogRepository, EmailLogRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IPasswordHistoryRepository, PasswordHistoryRepository>();
            services.AddScoped<ILoginAttemptLogRepository, LoginAttemptLogRepository>();
            services.AddScoped<IConfirmationTokenRepository, ConfirmationTokenRepository>();
            services.AddScoped<ILoginTokenRepository, LoginTokenRepository>();
            services.AddScoped<IservicesRepository, ServicesRepository>();

            // HBM Dashboard (PostgreSQL read replica)
            services.AddScoped<IHbmDashboardRepository, HbmDashboardRepository>();
            services.AddScoped<IHbmDashboardManager, HbmDashboardManager>();        }

        public static void SchedulerServicesConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            // Add background services here as needed
        }
    }
}
