using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManipulator.Domain.Entities
{
    public class UsuarioJaExisteException : Exception
    {
        public UsuarioJaExisteException(string nome)
        : base($"Já existe um usuário com o nome '{nome}'.")
        {
        }
    }
}
