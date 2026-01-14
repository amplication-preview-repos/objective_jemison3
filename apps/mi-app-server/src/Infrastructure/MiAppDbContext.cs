using MiApp.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MiApp.Infrastructure;

public class MiAppDbContext : DbContext
{
    public MiAppDbContext(DbContextOptions<MiAppDbContext> options)
        : base(options) { }

    public DbSet<UsuarioDbModel> Usuarios { get; set; }
}
