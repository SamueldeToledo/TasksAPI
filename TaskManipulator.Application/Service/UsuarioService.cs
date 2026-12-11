using AutoMapper;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;
using TaskManipulator.Application.DTO;
using TaskManipulator.Application.Interfaces;
using TaskManipulator.Domain.Entities;
using TaskManipulator.Domain.Interfaces;
using TaskManipulator.Infraestructure.Security;

namespace TaskManipulator.Application.Service
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IRepository<Usuario> _context;
        private readonly IConfiguration _configuration;

        public UsuarioService(IRepository<Usuario> context, IMapper mapper, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public UsuarioDTO Get(Expression<Func<UsuarioDTO, bool>> predicate)
        {
            throw new NotImplementedException();
        }

        public IList<UsuarioDTO> GetAll(Expression<Func<UsuarioDTO, bool>> predicate = null)
        {
            throw new NotImplementedException();
        }

        public void Post(UsuarioDTO entity)
        {
            var user = _context.Get(c => c.Nome == entity.Nome);
            if (user is not null)
                throw new UsuarioJaExisteException("Já existe um usuário com este nome.");

            var pepper = PasswordHarsher.GetConfiguredPepper(_configuration);
            var (salt, hash) = PasswordHarsher.HashPassword(entity.Senha, pepper);
            var newUser = new Usuario
            {
                Id = 0,
                Nome = entity.Nome,
                Senha = hash,
                DatAtl = DateTime.Now,
                DatCri = DateTime.Now,
                Status = true,
                Salt = salt
            };

            _context.Post(newUser);
            _context.Commit();
        }
    }
}
