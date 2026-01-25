using CleanArch.Application.Behaviors;
using CleanArch.Domain.Abstractions;
using CleanArch.Domain.Abstractions.Auth;
using CleanArch.Domain.Abstractions.Clients;
using CleanArch.Domain.Abstractions.Users;
using CleanArch.Infrastructure.Context;
using CleanArch.Infrastructure.Repositories;
using CleanArch.Infrastructure.Repositories.Auth;
using CleanArch.Infrastructure.Repositories.ClientsRepositories;
using CleanArch.Infrastructure.Repositories.UsersRepositories;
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
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserRepositoryDapper, UserRepositoryDapper>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Adicionar Configuracoes do jwt
            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

            // Adicionar servico de hash de senha
            services.AddScoped<IPasswordHash, PasswordHash>();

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
