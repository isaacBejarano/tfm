using Microsoft.EntityFrameworkCore;

namespace Api.Database;


public class SessionContext(IConfiguration config) : DbContext {
  // DB Provider
  protected override void OnConfiguring(DbContextOptionsBuilder ctxOpts)
      => ctxOpts.UseNpgsql(config.GetConnectionString("Postgres"));

  // DB Relations
  protected override void OnModelCreating(ModelBuilder model) {
    base.OnModelCreating(model);

    model.Entity<User>(user => {
      user.HasKey(u => u.Id); // PK
      user.HasIndex(u => u.Email).IsUnique();
    });

    model.Entity<Municipality>(municipality => {
      municipality.HasKey(m => m.Id); // PK
      municipality.HasIndex(m => m.Clima);
    });

    model.Entity<Crop>(crop => {
      crop.HasKey(c => c.Id); // PK
      crop.HasIndex(c => c.Species);
      crop.HasIndex(c => c.Clima);
      crop.HasIndex(c => c.SeedingSeason);
    });

    model.Entity<Vernacular>(vernacular => {
      vernacular.HasKey(v => v.Id); // PK
      vernacular.HasIndex(v => v.VernacularName);
      vernacular.HasIndex(v => v.Cultivar).IsUnique();

      // [*..*]
      vernacular.HasMany(a => a.Crops)
        .WithMany(v => v.Vernaculars)
        .UsingEntity<Dictionary<string, object>>(
          "tfm_vernaculars_crops",
          join => join
            .HasOne<Crop>()
            .WithMany()
            .OnDelete(DeleteBehavior.Cascade), // If a Crop is removed, delete its ID form the join table
          join => join
            .HasOne<Vernacular>()
            .WithMany()
            .OnDelete(DeleteBehavior.Cascade) // If a Vernacular is removed, delete its ID form the join table
        );
    });

    model.Entity<Agenda>(agenda => {
      agenda.HasKey(a => a.Id); // PK
      agenda.HasIndex(a => a.SeedingSeason);

      // FK [1..*] <- 1 same User in many Agendas
      agenda.HasOne(a => a.User)
        .WithMany()
        .HasForeignKey(a => a.UserId)
        .OnDelete(DeleteBehavior.Cascade); // If its User U is deleted, remove all its Agendas A1, A2... (they belong to same User)

      // FK [1..*] <- 1 same Municipality in many Agendas
      agenda.HasOne(a => a.Municipality)
        .WithMany()
        .HasForeignKey(a => a.MunicipalityId)
        .OnDelete(DeleteBehavior.Restrict); // If Municipality M is deleted, don't remove any Agenda A1, A2... (they belong to diff Users)

      // [*..*]
      agenda.HasMany(a => a.Crops)
        .WithMany(c => c.Agendas)
        .UsingEntity<Dictionary<string, object>>(
          "tfm_agendas_crops",
          join => join
            .HasOne<Crop>()
            .WithMany()
            .OnDelete(DeleteBehavior.Cascade), // If a Crop is removed, delete its ID form the join table
          join => join
            .HasOne<Agenda>()
            .WithMany()
            .OnDelete(DeleteBehavior.Cascade) // If an Agenda is removed, delete its ID form the join table
        );
    });
  }

  // DB Entities
  public DbSet<Municipality> Municipalities { get; set; }
  public DbSet<Vernacular> Vernaculars { get; set; }
  public DbSet<Crop> Crops { get; set; }
  public DbSet<Agenda> Agendas { get; set; }
  public DbSet<User> Users { get; set; }
}
