using System;

namespace Fretefy.Test.Domain.DTOs
{
    public class RegiaoCidadeResponse
    {
        public Guid Id { get; set; }
        public Guid RegiaoId { get; set; }
        public Guid CidadeId { get; set; }
        public string CidadeNome { get; set; }
        public string CidadeUF { get; set; }
    }
}