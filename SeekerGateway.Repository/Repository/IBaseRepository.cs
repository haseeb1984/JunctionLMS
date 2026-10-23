using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
namespace SeekerGateway.DataAccess
{
    public interface IBaseRepository<T> where T : class
    {
        IEnumerable<T> GetAll();
        IQueryable<T> GetAllCustom();
        IEnumerable<T> GetFindBy(Expression<Func<T, bool>> predicate);
        IQueryable<T> GetAllIncluding(params Expression<Func<T, object>>[] includeProperties);

        T GetById(object id);

        void Insert(T entity);
        void Delete(T entity);
        void Edit(T entity);
        int ExecuteSqlQuery(string sql);
        void Save();
    }



}
