using Microsoft.Extensions.DependencyInjection;
using MyRecipeBook.Domain.Repositories.User;
using MyRecipeBook.Domain.Security.PasswordHashing;
using MyRecipeBook.Infrastructure.DataAccess;
using MyRecipeBook.Infrastructure.DataAccess.Repositories;
using MyRecipeBook.Infrastructure.Security.PasswordHashing;
namespace MyRecipeBook.Infrastructure;

using FluentMigrator.Runner;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MyRecipeBook.Domain.Repositories;

public static class DependencyInjectionExtension
{
    extension(IServiceCollection services)
    {
        public void AddInfrastructure(IConfiguration configuration)
        {
            services.AddScoped<IPasswordHasher, Argon2PasswordHasher>();

            services.AddScoped<IUserWriteOnlyRepository, UserRepository>();
            services.AddScoped<IUserReadOnlyRepository, UserRepository>();
            
            services.AddDbContext<MyRecipeBookDbContext>(config =>
            {
                var connetionString = configuration.GetConnectionString("DbConnection")!;

                config.UseMySQL(connetionString);
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddFluentMigratorCore().ConfigureRunner(config =>
            {
                var connetionString = configuration.GetConnectionString("DbConnection")!;
                config
                .AddMySql5()
                .WithGlobalConnectionString(connetionString)
                .ScanIn(typeof(DependencyInjectionExtension).Assembly)
                .For.All();
            });
        }
    }
}
