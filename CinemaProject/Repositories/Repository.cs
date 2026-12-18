using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Linq.Expressions;

namespace CinemaProject.Repositories;

public class Repository<T> : IRepository<T> where T: class
{
    private readonly ApplicationDbContext context;// = new ApplicationDbContext ();
    protected readonly DbSet<T> Dbset ;
    public Repository(ApplicationDbContext context)
    {
        this.context= context;
        Dbset = context.Set<T>();

    }
    //CRUD

    //Create
    public async Task Create(T entity,CancellationToken CT =default)
    {
        await Dbset.AddAsync(entity);
       await CommitAsync();
    }

    //Edit
    public async Task Edit(T entity, CancellationToken CT = default)
    {
        Dbset.Update(entity);
        await CommitAsync();
    }

    //Delete
    public async Task Delete(T entity, CancellationToken CT = default)
    {
        Dbset.Remove(entity);
        await CommitAsync();
    }

    public async Task CommitAsync(CancellationToken CT = default)
    {
        try
        {
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            {
                Console.WriteLine(ex.InnerException?.Message?? ex.Message);
            }
        }
    }

        // Get
        public IQueryable<T> Get( Expression<Func<T,bool>>? expression = null, Expression<Func<T,object?>>[]? include=null,bool IsTracked = true)
        {
        var entities = Dbset.AsQueryable();

         //Add Filter 
           if (expression is not null)
           {
            entities = entities.Where(expression);
           }

           
         // Inculde
             if (include is not null)
             {
         
              foreach (var item in include)
              { 
                if (item is not null)
                entities = entities.Include(item);
              }
        

             }
           // Tracking
           if (!IsTracked)
           { 
            entities = entities.AsNoTracking(); 
           }

  

           return entities.AsQueryable();

        }

    public T? GetOne(Expression<Func<T, bool>>? expression = null, Expression<Func<T, object?>>[]? include = null, bool
        IsTracked = true)
    {
        return Get(expression, include,IsTracked).FirstOrDefault();
    }









}
