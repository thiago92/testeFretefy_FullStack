using Fretefy.Test.Domain.DTOs;
using Fretefy.Test.Domain.Entities;
using Fretefy.Test.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Fretefy.Test.Infra.EntityFramework.Repositories
{
    public class RegiaoRepository : IRegiaoRepository
    {
        private readonly DbSet<Regiao> _dbSet;
        private readonly DbContext _dbContext;

        public RegiaoRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = dbContext.Set<Regiao>();
        }

        public IQueryable<Regiao> List()
        {
            return _dbSet.Where(r => r.Ativo).AsQueryable();
        }

        public Regiao GetById(Guid id)
        {
            return _dbSet.Find(id);
        }

        public Regiao GetByIdWithCidades(Guid id)
        {
            return _dbSet
                .Include(r => r.Cidades)
                .ThenInclude(rc => rc.Cidade)
                .FirstOrDefault(r => r.Id == id && r.Ativo);
        }

        public Regiao Insert(Regiao entity)
        {
            _dbSet.Add(entity);
            _dbContext.SaveChanges();
            return entity;
        }

        public Regiao Update(Regiao entity)
        {
            // Carrega a entidade existente com suas cidades
            var existingRegiao = _dbSet
                .Include(r => r.Cidades)
                .FirstOrDefault(r => r.Id == entity.Id);

            if (existingRegiao == null)
                throw new InvalidOperationException("Região não encontrada");

            // Atualiza propriedades simples
            existingRegiao.Nome = entity.Nome;
            existingRegiao.Ativo = entity.Ativo;

            // Remove cidades que não estão mais na nova lista
            var cidadesParaRemover = existingRegiao.Cidades
                .Where(ec => !entity.Cidades.Any(c => c.CidadeId == ec.CidadeId))
                .ToList();

            foreach (var cidade in cidadesParaRemover)
            {
                // Use Entry em vez de RegiaoCidades.Remove
                _dbContext.Entry(cidade).State = EntityState.Deleted;
            }

            // Adiciona novas cidades
            foreach (var cidadeDto in entity.Cidades)
            {
                if (!existingRegiao.Cidades.Any(ec => ec.CidadeId == cidadeDto.CidadeId))
                {
                    existingRegiao.Cidades.Add(new RegiaoCidade
                    {
                        RegiaoId = existingRegiao.Id,
                        CidadeId = cidadeDto.CidadeId
                    });
                }
            }

            _dbContext.SaveChanges();
            return existingRegiao;
        }

        public bool Delete(Guid id)
        {
            var entity = GetById(id);
            if (entity == null) return false;

            _dbSet.Remove(entity);
            _dbContext.SaveChanges();
            return true;
        }

        public bool ExistsByName(string nome, Guid? ignoreId = null)
        {
            return _dbSet.Any(r =>
                r.Nome == nome &&
                r.Ativo &&
                (!ignoreId.HasValue || r.Id != ignoreId.Value));
        }

        public RegiaoResponse GetByIdWithCidadesInfo(Guid id)
        {
            var regiao = _dbSet
                .Where(r => r.Id == id)
                .Include(r => r.Cidades)
                .ThenInclude(rc => rc.Cidade)
                .FirstOrDefault();

            if (regiao == null) return null;

            return new RegiaoResponse
            {
                Id = regiao.Id,
                Nome = regiao.Nome,
                Ativo = regiao.Ativo,
                Cidades = regiao.Cidades?.Select(rc => new RegiaoCidadeResponse
                {
                    Id = rc.Id,
                    RegiaoId = rc.RegiaoId,
                    CidadeId = rc.CidadeId,
                    CidadeNome = rc.Cidade?.Nome,
                    CidadeUF = rc.Cidade?.UF
                }).ToList() ?? new List<RegiaoCidadeResponse>()
            };
        }

        public IEnumerable<RegiaoResponse> ListWithCidadesInfo()
        {
            var regioes = _dbSet
                .Include(r => r.Cidades)
                .ThenInclude(rc => rc.Cidade)
                .ToList();

            return regioes.Select(regiao => new RegiaoResponse
            {
                Id = regiao.Id,
                Nome = regiao.Nome,
                Ativo = regiao.Ativo,
                Cidades = regiao.Cidades?.Select(rc => new RegiaoCidadeResponse
                {
                    Id = rc.Id,
                    RegiaoId = rc.RegiaoId,
                    CidadeId = rc.CidadeId,
                    CidadeNome = rc.Cidade?.Nome,
                    CidadeUF = rc.Cidade?.UF
                }).ToList() ?? new List<RegiaoCidadeResponse>()
            });
        }

        public bool BulkUpdateStatus(IEnumerable<Guid> ids, bool ativo)
        {
            var idsList = ids?.ToList();
            if (idsList == null || !idsList.Any())
                return false;

            var regioes = _dbSet.Where(r => idsList.Contains(r.Id)).ToList();

            if (!regioes.Any())
                return false;

            foreach (var regiao in regioes)
            {
                regiao.Ativo = ativo;
            }

            _dbSet.UpdateRange(regioes);
            _dbContext.SaveChanges();
            return true;
        }

        public IEnumerable<Cidade> GetCidadesEmOutrasRegioes(List<Guid> cidadeIds, Guid? regiaoId = null)
        {
            var query = _dbContext.Set<RegiaoCidade>()
                .Where(rc => cidadeIds.Contains(rc.CidadeId))
                .Include(rc => rc.Cidade)
                .AsQueryable();

            // Exclui a região atual (para updates)
            if (regiaoId.HasValue)
            {
                query = query.Where(rc => rc.RegiaoId != regiaoId.Value);
            }

            return query
                .Select(rc => rc.Cidade)
                .Distinct()
                .ToList();
        }
    }
}