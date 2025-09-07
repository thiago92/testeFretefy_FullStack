using Fretefy.Test.Domain.DTOs;
using Fretefy.Test.Domain.Entities;
using Fretefy.Test.Domain.Interfaces;
using Fretefy.Test.Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Fretefy.Test.Domain.Services
{
    public class RegiaoService : IRegiaoService
    {
        private readonly IRegiaoRepository _regiaoRepository;

        public RegiaoService(IRegiaoRepository regiaoRepository)
        {
            _regiaoRepository = regiaoRepository;
        }

        public RegiaoResponse Get(Guid id)
        {
            return _regiaoRepository.GetByIdWithCidadesInfo(id);
        }

        public IEnumerable<RegiaoResponse> List()
        {
            return _regiaoRepository.ListWithCidadesInfo();
        }

        public RegiaoResponse Create(Regiao regiao)
        {
            if (_regiaoRepository.ExistsByName(regiao.Nome))
                throw new InvalidOperationException("Já existe uma região com este nome.");

            var createdRegiao = _regiaoRepository.Insert(regiao);
            return _regiaoRepository.GetByIdWithCidadesInfo(createdRegiao.Id);
        }

        public RegiaoResponse Update(Regiao regiao)
        {
            if (_regiaoRepository.ExistsByName(regiao.Nome, regiao.Id))
                throw new InvalidOperationException("Já existe uma região com este nome.");

            var updatedRegiao = _regiaoRepository.Update(regiao);
            return _regiaoRepository.GetByIdWithCidadesInfo(updatedRegiao.Id);
        }

        public bool Delete(Guid id)
        {
            return _regiaoRepository.Delete(id);
        }

        public bool ActivateRegioes(IEnumerable<Guid> ids)
        {
            return _regiaoRepository.BulkUpdateStatus(ids, true);
        }

        public bool DeactivateRegioes(IEnumerable<Guid> ids)
        {
            return _regiaoRepository.BulkUpdateStatus(ids, false);
        }
    }
}