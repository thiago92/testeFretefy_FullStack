using System;
using System.Collections.Generic;

namespace Fretefy.Test.Domain.Entities
{
    public class Regiao : IEntity
    {
        public Regiao()
        {
        }

        public Regiao(string nome)
        {
            Id = Guid.NewGuid();
            Nome = nome;
            Ativo = true;
        }

        public Guid Id { get; set; }
        public string Nome { get; set; }
        public bool Ativo { get; set; }
        public virtual ICollection<RegiaoCidade> Cidades { get; set; }
    }
}