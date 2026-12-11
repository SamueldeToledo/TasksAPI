using AutoMapper;
using TaskManipulator.Application.DTO;
using TaskManipulator.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManipulator.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<UsuarioDTO, Usuario>().ReverseMap();
            CreateMap<ContatosDTO, Contatos>().ReverseMap();
        }
    }
}
