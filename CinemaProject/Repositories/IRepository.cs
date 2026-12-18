using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Linq.Expressions;



public interface IRepository<T> where T: class
{
    //CRUD

    //Create
     Task Create(T entity, CancellationToken CT = default);

    //Edit
    Task Edit(T entity, CancellationToken CT = default);


    //Delete
    Task Delete(T entity, CancellationToken CT = default);


    Task CommitAsync(CancellationToken CT = default);


    // Get
    public IQueryable<T> Get(Expression<Func<T, bool>>? expression = null, Expression<Func<T, object?>>[]? include = null, bool IsTracked = true);


    public T? GetOne(Expression<Func<T, bool>>? expression = null, Expression<Func<T, object?>>[]? include = null, bool
        IsTracked = true);
   







}
