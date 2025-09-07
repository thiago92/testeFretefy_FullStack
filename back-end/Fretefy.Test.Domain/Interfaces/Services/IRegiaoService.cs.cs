using Fretefy.Test.Domain.DTOs;
using Fretefy.Test.Domain.Entities;
using System;
using System.Collections.Generic;

namespace Fretefy.Test.Domain.Interfaces
{
    public interface IRegiaoService
    {
        RegiaoResponse Get(Guid id);
        IEnumerable<RegiaoResponse> List();
        RegiaoResponse Create(Regiao regiao);
        RegiaoResponse Update(Regiao regiao);
        bool Delete(Guid id);
        bool ActivateRegioes(IEnumerable<Guid> ids);
        bool DeactivateRegioes(IEnumerable<Guid> ids);
    }
}