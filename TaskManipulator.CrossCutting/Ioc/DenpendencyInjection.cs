
using TaskManipulator.CrossCutting.Interface;
using TaskManipulator.CrossCutting.Jwt;
using TaskManipulator.Domain.Interfaces;
using TaskManipulator.Infraestructure.Context;
using TaskManipulator.Infraestructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskManipulator.Application.Service;
using TaskManipulator.Application.Interfaces;
using TaskManipulator.Application.Mappings;

namespace TaskManipulator.CrossCutting.Ioc
{
    public static class DenpendencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("BloggingDatabase")));
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IUsuario, UsuarioRepositoy>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IContatosService, ContatosService>();
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(MappingProfile).Assembly));
            return services;
        }
    }
}

