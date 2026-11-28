using Microsoft.EntityFrameworkCore;

namespace Api.Database;


public class SessionContext(IConfiguration config) : DbContext {
  // DB CONFIG (provider)
  protected override void OnConfiguring(DbContextOptionsBuilder ctxOpts)
      => ctxOpts.UseNpgsql(config.GetConnectionString("Postgres"));

  // DB ENTITIES
  public DbSet<Municipality> Municipalities { get; set; }
  public DbSet<Vernacular> Vernaculars { get; set; }
  public DbSet<Crop> Crops { get; set; }
  public DbSet<Agenda> Agendas { get; set; }
  public DbSet<User> Users { get; set; }
}
