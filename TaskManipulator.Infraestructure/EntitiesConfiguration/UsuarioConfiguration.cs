using TaskManipulator.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManipulator.Infraestructure.EntitiesConfiguration
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("TB_USUARIO");
            builder.HasKey(f => f.Id);
            builder.Property(f => f.Nome).HasColumnName("NOME").HasAnnotation("Description", "Nome do usuário").IsRequired();
            builder.Property(f => f.Senha).HasColumnName("SENHA").HasAnnotation("Description", "Senha do usuário").IsRequired();
            builder.Property(f => f.Salt).HasColumnName("SALT").HasAnnotation("Description", "Salt da senha").IsRequired();
            builder.Property(f => f.DatCri).HasColumnName("DATACRI").HasAnnotation("Description", "Data de criação do usuário");
            builder.Property(f => f.DatAtl).HasColumnName("DATATL").HasAnnotation("Description", "Data de atualização do usuário");
        }
    }
}
