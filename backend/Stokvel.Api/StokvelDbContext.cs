using Microsoft.EntityFrameworkCore;

namespace Stokvel.Api.Data;

public class StokvelDbContext : DbContext
{
    public StokvelDbContext(DbContextOptions<StokvelDbContext> options)
        : base(options)
    {
    }
}