using Domain.Entitity;
using Microsoft.EntityFrameworkCore;

namespace Infra;

public class EmpDbContext : DbContext
{
    public EmpDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Emp> Emp { get; set; }
};