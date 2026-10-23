using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Linq.Expressions;
using SeekerGateway.Models;

namespace SeekerGateway.DataAccess
{ 
    public class BaseRepository<T> : IDisposable, IBaseRepository<T> where T : class
    {
        protected SIContext _entities;
        protected readonly IDbSet<T> _dbset;

        public BaseRepository()
        {
            _entities = new SIContext();
            _dbset = _entities.Set<T>();
        }

        public virtual IEnumerable<T> GetAll()
        {
            return _dbset.AsEnumerable<T>();
        }

        public IQueryable<T> GetAllCustom()
        {
            return _dbset.AsQueryable();
        }

        public IQueryable<T> GetAllIncluding(params Expression<Func<T, object>>[] includeProperties)
        {
            IQueryable<T> query = _dbset.AsQueryable<T>();
            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }
            return query;
        }

        public IEnumerable<T> GetFindBy(System.Linq.Expressions.Expression<Func<T, bool>> predicate)
        {

            IEnumerable<T> query = _dbset.Where(predicate).AsEnumerable();
            return query;
        }

        public virtual T GetById(object id)
        {
            return _dbset.Find(id);
        }

        public virtual void Insert(T entity)
        {
            _dbset.Add(entity);
        }

        public virtual void Delete(T entity)
        {
            _dbset.Remove(entity);
        }

        public virtual void Edit(T entity)
        {
            _entities.Entry(entity).State = System.Data.Entity.EntityState.Modified;
        }

        public virtual int ExecuteSqlQuery(string sql)
        {
            int ret = 0;
            System.Data.SqlClient.SqlConnection connection = new System.Data.SqlClient.SqlConnection(_entities.Database.Connection.ConnectionString);
            System.Data.SqlClient.SqlCommand command = new System.Data.SqlClient.SqlCommand(sql, connection);
            command.Connection.Open();
            ret = (int)command.ExecuteScalar();
            command.Connection.Close();
            return ret;
        }

        public virtual void Save()
        {
            _entities.SaveChanges();
        }






        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _entities.Dispose();
            }
        }


    }

}
