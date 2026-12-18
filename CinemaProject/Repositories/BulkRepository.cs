using Microsoft.EntityFrameworkCore;

namespace CinemaProject.Repositories;

public class BulkRepository<T> : Repository<T> ,IBulkRepository<T> where T : class
{
    public BulkRepository(ApplicationDbContext context) : base(context)
    {
    }

    // Add Range 

    public async Task CreateRngeAsync(IEnumerable<T> entities, CancellationToken CT = default)
    {
        foreach (var item in entities)
        {

            await Dbset.AddRangeAsync(entities, CT);
        } 
        
    }

    public async Task DeleteRangeAsync(IEnumerable<T> entities, CancellationToken CT = default)
    {
        Dbset.RemoveRange(entities);
    
    }
}

