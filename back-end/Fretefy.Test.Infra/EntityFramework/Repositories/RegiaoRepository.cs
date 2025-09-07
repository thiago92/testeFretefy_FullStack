using Fretefy.Test.Domain.Entities;
using Fretefy.Test.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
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

            entity.Ativo = false;
            _dbSet.Update(entity);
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
    }
}