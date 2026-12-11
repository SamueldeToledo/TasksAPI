using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace TaskManipulator.Domain.Entities
{
    public class Contatos
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        [JsonIgnore]
        public DateTime DatCri { get; set; }
        [JsonIgnore]
        public DateTime DatAlt { get; set; }
    }
}

