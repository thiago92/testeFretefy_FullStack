using Fretefy.Test.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Fretefy.Test.Domain.Interfaces
{
    public interface IRegiaoService
    {
        IEnumerable<Regiao> List();
        Regiao GetById(Guid id);
        Regiao Create(Regiao regiao);
        Regiao Update(Regiao regiao);
        bool Delete(Guid id);
        string Export();
    }
}