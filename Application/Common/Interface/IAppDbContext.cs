using Domain.Todos;
using Microsoft.EntityFrameworkCore;

namespace Application.Common.Interface;

public interface IAppDbContext
{
    DbSet<Todo>Todos{get;}

    Task<int>SaveChangesAsync(CancellationToken cancellation);


}