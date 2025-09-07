using System;
using System.Collections.Generic;

namespace Fretefy.Test.Domain.DTOs
{
    public class RegiaoResponse
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public bool Ativo { get; set; }
        public List<RegiaoCidadeResponse> Cidades { get; set; } = new List<RegiaoCidadeResponse>();
    }
}