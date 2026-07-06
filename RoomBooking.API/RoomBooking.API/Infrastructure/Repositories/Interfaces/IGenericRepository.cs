using System.Linq.Expressions;

namespace RoomBooking.API.Infrastructure.Repositories.Interfaces;

public interface IGenericRepository<T> where T : class
{
    IQueryable<T> Query();

    Task<List<T>> GetAllAsync();

    Task<T?> GetByIdAsync(object id);

    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

    Task AddAsync(T entity);

    void Update(T entity);

    void Delete(T entity);
}