using System.Linq.Expressions;

namespace TaskManipulator.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    IList<T> GetAll(Expression<Func<T, bool>>? predicate = null);
    T? Get(Expression<Func<T, bool>> predicate);
    Task<int> CountAsync(Expression<Func<T, bool>> predicate);
    Task<List<T>> GetPageAsync<TKey>(
        Expression<Func<T, bool>> predicate,
        Expression<Func<T, TKey>> orderBy,
        int skip,
        int take);
    void Post(T entity);
    void Put(T entity);
    void Delete(T entity);
    void Commit();
}
