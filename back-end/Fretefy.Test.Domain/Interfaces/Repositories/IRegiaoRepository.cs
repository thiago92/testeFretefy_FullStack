using Fretefy.Test.Domain.DTOs;
using Fretefy.Test.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Fretefy.Test.Domain.Interfaces.Repositories
{
    public interface IRegiaoRepository
    {
        IQueryable<Regiao> List();
        Regiao GetById(Guid id);
        Regiao GetByIdWithCidades(Guid id);
        Regiao Insert(Regiao entity);
        Regiao Update(Regiao entity);
        bool Delete(Guid id);
        bool ExistsByName(string nome, Guid? ignoreId = null);
        RegiaoResponse GetByIdWithCidadesInfo(Guid id);
        IEnumerable<RegiaoResponse> ListWithCidadesInfo();
        bool BulkUpdateStatus(IEnumerable<Guid> ids, bool ativo);
        IEnumerable<Cidade> GetCidadesEmOutrasRegioes(List<Guid> cidadeIds, Guid? regiaoId = null);
    }
}