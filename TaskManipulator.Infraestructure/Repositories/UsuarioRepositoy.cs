using Microsoft.Extensions.Configuration;
using TaskManipulator.Domain.Entities;
using TaskManipulator.Domain.Interfaces;
using TaskManipulator.Infraestructure.Context;
using TaskManipulator.Infraestructure.Security;

namespace TaskManipulator.Infraestructure.Repositories
{
    public class UsuarioRepositoy : IUsuario
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public UsuarioRepositoy(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public Usuario GetLogin(string nome, string senha)
        {
            var pepper = PasswordHarsher.GetConfiguredPepper(_configuration);
            var entity = _context.Usuarios.FirstOrDefault(u => u.Nome == nome);
            var senhaValida = entity is not null &&
                PasswordHarsher.VerifyPassword(
                    senha,
                    pepper,
                    entity.Salt ?? string.Empty,
                    entity.Senha ?? string.Empty);

            return senhaValida ? entity! : null!;
        }
    }
}
