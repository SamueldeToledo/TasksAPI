using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TaskManipulator.Domain.Entities;

namespace TaskManipulator.Infraestructure.EntitiesConfiguration
{
    public class ContatosConfiguration : IEntityTypeConfiguration<Contatos>
    {
        public void Configure(EntityTypeBuilder<Contatos> builder)
        {
            builder.ToTable("TB_CONTATOS");
            builder.HasKey(f => f.Id);
            builder.Property(f => f.Nome).HasColumnName("NOME").HasAnnotation("Description", "Nome do contato").IsRequired();
            builder.Property(f => f.Email).HasColumnName("EMAIL").HasAnnotation("Description", "Email do contato").IsRequired();
            builder.Property(f => f.Telefone).HasColumnName("TELEFONE").HasAnnotation("Description", "Telefone do contato").IsRequired();
            builder.Property(f => f.DatCri).HasColumnName("DATACRI").HasAnnotation("Description", "Data de criação do contato");
            builder.Property(f => f.DatAlt).HasColumnName("DATATL").HasAnnotation("Description", "Data de atualização do contato");
        }
    }
}
