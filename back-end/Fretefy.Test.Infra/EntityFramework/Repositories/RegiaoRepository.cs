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
            _dbSet.Update(entity);
            _dbContext.SaveChanges();
            return entity;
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
    }
}