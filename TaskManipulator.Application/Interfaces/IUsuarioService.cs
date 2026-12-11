using TaskManipulator.Application.DTO;
using TaskManipulator.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace TaskManipulator.Application.Interfaces
{
    public interface IUsuarioService
    {
        void Post(UsuarioDTO entity);

    }
}
