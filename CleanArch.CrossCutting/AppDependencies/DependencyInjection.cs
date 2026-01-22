using CleanArch.Application.Clients.Commands.Validations;
using CleanArch.Domain.Abstractions;
using CleanArch.Infrastructure.Context;
using CleanArch.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Reflection;

namespace CleanArch.CrossCutting.AppDependencies
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(
                    configuration.GetConnectionString("DefaultConnection")
                )
            );

            // adicionar conexao do dapper
            services.AddScoped<IDbConnection>(sp =>
                new Npgsql.NpgsqlConnection(
                    configuration.GetConnectionString("DefaultConnection")
                )
            );


            services.AddScoped<IClientRepository, ClientRepository>();
            services.AddScoped<IClientrepositoryDapper, ClientrepositoryDapper>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Config mediatR para registrar os manipuladores de comandos e consultas e registrar behavior para validations
            var handlers = AppDomain.CurrentDomain.Load("CleanArch.Application");
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(handlers);
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });


            //Definindo validadores com FluentValidation
            services.AddValidatorsFromAssembly(Assembly.Load("CleanArch.Application"));

            return services;
        }
    }
}
