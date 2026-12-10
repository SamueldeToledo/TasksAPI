using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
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
        private readonly IMapper _mapper;

        public UsuarioService(IRepository<Usuario> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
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
            var user = _context.Get(C=> C.Nome == entity.Nome);

            if (user is not null)
                throw new UsuarioJaExisteException("Já existe um usuário com este nome.");

            var pepper = "cH/KDWFobFSu1Dz+DoR4yZLnF6rZlXmR26bxKoskTZs="; // Replace with your actual pepper value    
            var (salt, hash) = PasswordHarsher.HashPassword(entity.Senha, pepper);
            var NewUser = new Usuario() { Id = 0, Nome = entity.Nome, Senha = hash, DatAtl = DateTime.Now, DatCri = DateTime.Now, Status = true, Salt = salt };

            _context.Post(NewUser);
            _context.Commit();
        }

        //public void Put(UsuarioDTO entity)
        //{
        //    var UpdateUser = new Usuario() { Id = entity.Id, Nome = entity.Nome, Senha = entity.Senha, DatAtl = DateTime.Now, DatCri = DateTime.Now, Status = true };
        //    _context.Put(UpdateUser);
        //    _context.Commit();
        //}
        //public void Delete(Usuario entity)
        //{
        //    _context.Delete(entity);
        //    _context.Commit();
        //}


    }
}
