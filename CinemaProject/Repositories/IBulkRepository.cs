using Microsoft.EntityFrameworkCore;

namespace CinemaProject.Repositories;

public interface IBulkRepository<T> : IRepository<T> where T : class
{
   

    Task CreateRngeAsync(IEnumerable<T> entities, CancellationToken CT = default);

  Task DeleteRangeAsync(IEnumerable<T> entities, CancellationToken CT = default);
 }

