using TaskManipulator.Domain.Entities;
using TaskManipulator.Domain.Interfaces;
using TaskManipulator.Infraestructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using TaskManipulator.Infraestructure.Security;

namespace TaskManipulator.Infraestructure.Repositories
{
    public class UsuarioRepositoy : IUsuario
    {
        private readonly AppDbContext _context;

        public UsuarioRepositoy(AppDbContext context)
        {
            _context = context;
        }

        public Usuario GetLogin(string nome, string senha)
        {
            var pepper = "cH/KDWFobFSu1Dz+DoR4yZLnF6rZlXmR26bxKoskTZs=";     
            var entity = _context.Usuarios.FirstOrDefault(u => u.Nome == nome);
            var senhaValida = entity is not null &&
                                PasswordHarsher.VerifyPassword(
                                    senha,
                                    pepper,
                                    entity.Salt ?? string.Empty,
                                    entity.Senha ?? string.Empty);

            if (!senhaValida)
            {
                return null!;
            }

            return entity!;
        }


    }
}
