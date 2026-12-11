using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TaskManipulator.Domain.Interfaces;
using TaskManipulator.Infraestructure.Context;

namespace TaskManipulator.Infraestructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _context;

    public Repository(AppDbContext context)
    {
        _context = context;
    }

    public T? Get(Expression<Func<T, bool>> predicate)
    {
        return _context.Set<T>().FirstOrDefault(predicate);
    }

    public IList<T> GetAll(Expression<Func<T, bool>>? predicate = null)
    {
        IQueryable<T> query = _context.Set<T>().AsNoTracking();
        if (predicate is not null)
            query = query.Where(predicate);

        return query.ToList();
    }

    public Task<int> CountAsync(Expression<Func<T, bool>> predicate)
    {
        return _context.Set<T>().CountAsync(predicate);
    }

    public Task<List<T>> GetPageAsync<TKey>(
        Expression<Func<T, bool>> predicate,
        Expression<Func<T, TKey>> orderBy,
        int skip,
        int take)
    {
        return _context.Set<T>()
            .AsNoTracking()
            .Where(predicate)
            .OrderBy(orderBy)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public void Post(T entity) => _context.Set<T>().Add(entity);
    public void Put(T entity) => _context.Set<T>().Update(entity);
    public void Delete(T entity) => _context.Set<T>().Remove(entity);
    public void Commit() => _context.SaveChanges();
}
