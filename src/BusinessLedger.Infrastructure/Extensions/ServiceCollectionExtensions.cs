


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BusinessLedger.Domain.Entities;
using BusinessLedger.Domain.Interfaces;
using BusinessLedger.Domain.Interfaces.Utilities;
using BusinessLedger.Domain.Repositories;
using BusinessLedger.Infrastructure.Authorization;
using BusinessLedger.Infrastructure.Authorization.Requirements.MinimumAgeRequirement;
using BusinessLedger.Infrastructure.Authorization.Services;
using BusinessLedger.Infrastructure.Utilities.Api;
using BusinessLedger.Infrastructure.Utilities.Encryption;
using BusinessLedger.Infrastructure.Utilities.Excel;
using BusinessLedger.Infrastructure.Persistence;
using BusinessLedger.Infrastructure.Repositories;
using BusinessLedger.Infrastructure.Seeders.DropDownDetailsSeeder;
using BusinessLedger.Infrastructure.Seeders.ProjectsSeeder;
using BusinessLedger.Infrastructure.Seeders.RolesSeeder;
using BusinessLedger.Infrastructure.Seeders.UsersSeeder;
using BusinessLedger.Infrastructure.Utilities.Word;

namespace BusinessLedger.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<MyApplicationDbContext>(options => 
                options.UseSqlServer(connectionString)
                    .EnableSensitiveDataLogging());

            services.AddIdentityApiEndpoints<User>()
                .AddRoles<IdentityRole>()
                .AddClaimsPrincipalFactory<BusinessLedgerClaimsPrincipalFactory>()
                .AddEntityFrameworkStores<MyApplicationDbContext>();

            // Seeders
            services.AddScoped<IDropDownDetailsSeeder, DropDownDetailsSeeder>();
            services.AddScoped<IRolesSeeder, RolesSeeder>();
            services.AddScoped<IUsersSeeder, UsersSeeder>();
            services.AddScoped<IProjectsSeeder, ProjectsSeeder>();

            // Repository registrations
            services.AddScoped<IDropDownCategoryRepository, DropDownCategoryRepository>();
            services.AddScoped<IDropDownDetailsRepository, DropDownDetailsRepository>();
            services.AddScoped<IProjectsRepository, ProjectsRepository>();
            services.AddScoped<IErrorLogRepository, ErrorLogRepository>();
            services.AddScoped<IMediaLibraryRepository, MediaLibraryRepository>();
            services.AddScoped<IBusinessRecordsRepository, BusinessRecordsRepository>();
            services.AddScoped<ITransactionsRepository, TransactionsRepository>();

            // External APIs — inject IApiConnector to call absolute URLs. An API with its own base address and timeout
            // registers a named HttpClient and wraps it in an ApiConnector, for example:
            //   services.AddHttpClient("MyApi", client => client.BaseAddress = new Uri(configuration["MyApi:BaseUrl"]!));
            //   services.AddTransient<IMyApiClient>(sp => new MyApiClient(
            //       new ApiConnector(sp.GetRequiredService<IHttpClientFactory>().CreateClient("MyApi"))));
            services.AddHttpClient<IApiConnector, ApiConnector>();

            services.AddAuthorizationBuilder()
                // THIS is only a sample of policy that you can add. You can modify or remove it as needed. The policy below requires the user to have a claim of "Nationality" with a value of either "Filipino" or "American".
                //.AddPolicy(PolicyNames.HasNationality, policy => policy.RequireClaim(AppClaimTypes.Nationality,
                //    "Filipino","American"))
                // This is a sample of custom policy that you can add. You can modify or remove it as needed. The policy below requires the user to have a claim of "DateOfBirth" which is used to determine if the user is at least 20 years old.
                .AddPolicy(PolicyNames.AtLeast20, policy => policy.AddRequirements(new MinimumAgeRequirement(20)));

            services.AddScoped<IAuthorizationHandler, MinimumAgeRequirementHandler>();
            services.AddScoped<IProjectAuthorizationService, ProjectAuthorizationService>();
            services.AddScoped<ILedgerAuthorizationService, LedgerAuthorizationService>();

            // Encryption — key is a base64 32-byte value, kept in user secrets (Encryption:Key)
            var encryptionKey = configuration["Encryption:Key"] ??
                                throw new InvalidOperationException("Encryption:Key is not configured.");
            services.AddSingleton<IEncryptionService>(new EncryptionService(Convert.FromBase64String(encryptionKey)));

            // Documents — processed in memory, nothing is written to disk
            services.AddSingleton<IExcelReaderService, ExcelReaderService>();
            services.AddSingleton<IWordDocumentService, WordDocumentService>();
        }
    }
}
