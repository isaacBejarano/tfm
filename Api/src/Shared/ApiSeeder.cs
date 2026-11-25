using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.OpenApi;

namespace Api.Database;

public static class ApiSeeder {
  // Seed USER
  // ad-hoc custom static methods to avoid sensitive data tracked in migration snapshots
  public static WebApplication SeedUser(this WebApplication api) {
    using (var scope = api.Services.CreateScope()) {
      using var ctx = scope.ServiceProvider.GetRequiredService<SessionContext>();

      try {
        ctx.Database.EnsureCreated();
        User? anyUser = ctx.Users.FirstOrDefault();

        if (anyUser == null) {
          User seedUser1 = new() {
            Email = Environment.GetEnvironmentVariable("USER_1_EMAIL")!,
            Password = Environment.GetEnvironmentVariable("USER_1_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_1_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser2 = new() {
            Email = Environment.GetEnvironmentVariable("USER_2_EMAIL")!,
            Password = Environment.GetEnvironmentVariable("USER_2_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_2_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser3 = new() {
            Email = Environment.GetEnvironmentVariable("USER_3_EMAIL")!,
            Password = Environment.GetEnvironmentVariable("USER_3_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_3_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser4 = new() {
            Email = Environment.GetEnvironmentVariable("USER_4_EMAIL")!,
            Password = Environment.GetEnvironmentVariable("USER_4_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_4_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser5 = new() {
            Email = Environment.GetEnvironmentVariable("USER_5_EMAIL")!,
            Password = Environment.GetEnvironmentVariable("USER_5_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_5_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser6 = new() {
            Email = Environment.GetEnvironmentVariable("USER_6_EMAIL")!,
            Password = Environment.GetEnvironmentVariable("USER_6_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_6_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser7 = new() {
            Email = Environment.GetEnvironmentVariable("USER_7_EMAIL")!,
            Password = Environment.GetEnvironmentVariable("USER_7_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_7_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser8 = new() {
            Email = Environment.GetEnvironmentVariable("USER_8_EMAIL")!,
            Password = Environment.GetEnvironmentVariable("USER_8_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_8_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser9 = new() {
            Email = Environment.GetEnvironmentVariable("USER_9_EMAIL")!,
            Password = Environment.GetEnvironmentVariable("USER_9_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_9_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser10 = new() {
            Email = Environment.GetEnvironmentVariable("USER_10_EMAIL")!,
            Password = Environment.GetEnvironmentVariable("USER_10_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_10_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser11 = new() {
            Email = Environment.GetEnvironmentVariable("USER_11_EMAIL")!,
            Password = Environment.GetEnvironmentVariable("USER_11_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_11_NAME")!,
            Roles = [UserRole.Admin.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser12 = new() {
            Email = Environment.GetEnvironmentVariable("USER_12_EMAIL")!,
            Password = Environment.GetEnvironmentVariable("USER_12_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_12_NAME")!,
            Roles = [UserRole.Admin.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser13 = new() {
            Email = Environment.GetEnvironmentVariable("USER_13_EMAIL")!,
            Password = Environment.GetEnvironmentVariable("USER_13_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_13_NAME")!,
            Roles = [UserRole.Super.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };

          ctx.Users.AddRange(
            seedUser1,
            seedUser2,
            seedUser3,
            seedUser4,
            seedUser5,
            seedUser6,
            seedUser7,
            seedUser8,
            seedUser9,
            seedUser10,
            seedUser11,
            seedUser12,
            seedUser13
          );

          ctx.SaveChanges();
        }
      }
      catch (Exception) {
        throw;
      }

      return api;
    }
  }

  // Seed MUNICIPALITY
  public static WebApplication SeedMunicipality(this WebApplication api) {
    using (var scope = api.Services.CreateScope()) {
      using var ctx = scope.ServiceProvider.GetRequiredService<SessionContext>();

      try {
        ctx.Database.EnsureCreated();
        Municipality? anyMunicipality = ctx.Municipalities.FirstOrDefault();

        // TODO: bulk form CSV
        // TODO: FE filter out those without POI + future work POI ~600
        if (anyMunicipality == null) {

          // 16,01,051,3,Agurain/Salvatierra,"42,85162","-2,39123",Cfb,"winter, spring, summer, fall",ES
          Municipality agurain = new() {
            CodeState = EnumDictionary.stateES[StateES.Euskadi].Code,
            CodeCounty = "01", // admin 1
            CodeMunicipality = "051", // admin 2
            CodeControl = "3",
            Name = "Agurain/Salvatierra",
            Lat = "42,85162",
            Lon = "-2,39123",
            Clima = Clima.Cfb.GetDisplayName(),
            Seasons = [
              EnumDictionary.seasonEN[Season.Winter],
              EnumDictionary.seasonEN[Season.Spring],
              EnumDictionary.seasonEN[Season.Summer],
              EnumDictionary.seasonEN[Season.Fall]
            ],
            Country = Country.ES.GetDisplayName(),
            //
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };

          ctx.Municipalities.AddRange(agurain);
          ctx.SaveChanges();
        }
      }
      catch (Exception) {
        throw;
      }

      return api;
    }
  }
}
