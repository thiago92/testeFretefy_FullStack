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
            // Validação de nome duplicado
            if (_regiaoRepository.ExistsByName(regiao.Nome))
                throw new InvalidOperationException("Já existe uma região com este nome.");

            // Validação de cidades duplicadas
            ValidarCidadesParaRegiao(regiao.Cidades);

            var createdRegiao = _regiaoRepository.Insert(regiao);
            return _regiaoRepository.GetByIdWithCidadesInfo(createdRegiao.Id);
        }

        public RegiaoResponse Update(Regiao regiao)
        {
            // Validação de nome duplicado
            if (_regiaoRepository.ExistsByName(regiao.Nome, regiao.Id))
                throw new InvalidOperationException("Já existe uma região com este nome.");

            // Validação de cidades duplicadas
            ValidarCidadesParaRegiao(regiao.Cidades, regiao.Id);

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

        private void ValidarCidadesParaRegiao(IEnumerable<RegiaoCidade> cidades, Guid? regiaoId = null)
        {
            if (cidades == null || !cidades.Any())
                throw new ArgumentException("Pelo menos uma cidade deve ser informada para a região");

            var cidadeIds = cidades.Select(c => c.CidadeId).Distinct().ToList();

            // Verifica se as cidades já estão em outras regiões
            var cidadesDuplicadas = _regiaoRepository.GetCidadesEmOutrasRegioes(cidadeIds, regiaoId);

            if (cidadesDuplicadas.Any())
            {
                var nomesCidades = cidadesDuplicadas.Select(c => c.Nome);
                throw new InvalidOperationException(
                    $"As seguintes cidades já estão em outras regiões: {string.Join(", ", nomesCidades)}");
            }
        }
    }
}