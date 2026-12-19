using CsvHelper;
using Microsoft.OpenApi;

namespace Api.Database;

public static class ApiSeeder {
  // CsvHelper Opts
  private static readonly CsvReaderOptions _csvReadOptions = new() {
    SkipLines = 0, // skip header row
    Separator = ',',
    Quote = '"',
    TrimWhitespace = true,
    SkipEmptyLines = false,
    AllowLineBreaksInQuotes = false,
    MalformedData = CsvMalformedDataHandling.Throw,
    FieldCountMismatch = CsvFieldCountHandling.Throw,
    MissingField = CsvMissingFieldHandling.Throw,
    // hook on bad quoting or field count mismatch
    OnMalformedRecord = error => Console.WriteLine(
      $"Record {error.RecordNumber}: {error.Reason} at byte {error.ByteOffset}, skipped: {error.Skipped}: {error.RawRecord}"
    ),
    // hook on types unable to map, such as a field that does not parse
    OnRecordError = error => {
      Console.WriteLine($"ERROR: CSV Parse on Row '{error.RowNumber}', Byte '{error.ByteOffset}'");
      return false; // 'false' -> throw exception
    },
  };

  // Seed USER
  // ad-hoc custom static methods to avoid sensitive data tracked in migration snapshots
  public static WebApplication SeedUser(this WebApplication api) {
    using (var scope = api.Services.CreateScope()) {
      using var ctx = scope.ServiceProvider.GetRequiredService<SessionContext>();

      try {
        // ctx.Database.EnsureCreated();
        User? anyUser = ctx.Users.FirstOrDefault();

        if (anyUser == null) {
          User seedUser1 = new() {
            Email = Environment.GetEnvironmentVariable("USER_1_EMAIL")!.Trim().ToLowerInvariant(),
            Password = Environment.GetEnvironmentVariable("USER_1_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_1_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser2 = new() {
            Email = Environment.GetEnvironmentVariable("USER_2_EMAIL")!.Trim().ToLowerInvariant(),
            Password = Environment.GetEnvironmentVariable("USER_2_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_2_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser3 = new() {
            Email = Environment.GetEnvironmentVariable("USER_3_EMAIL")!.Trim().ToLowerInvariant(),
            Password = Environment.GetEnvironmentVariable("USER_3_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_3_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser4 = new() {
            Email = Environment.GetEnvironmentVariable("USER_4_EMAIL")!.Trim().ToLowerInvariant(),
            Password = Environment.GetEnvironmentVariable("USER_4_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_4_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser5 = new() {
            Email = Environment.GetEnvironmentVariable("USER_5_EMAIL")!.Trim().ToLowerInvariant(),
            Password = Environment.GetEnvironmentVariable("USER_5_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_5_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser6 = new() {
            Email = Environment.GetEnvironmentVariable("USER_6_EMAIL")!.Trim().ToLowerInvariant(),
            Password = Environment.GetEnvironmentVariable("USER_6_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_6_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser7 = new() {
            Email = Environment.GetEnvironmentVariable("USER_7_EMAIL")!.Trim().ToLowerInvariant(),
            Password = Environment.GetEnvironmentVariable("USER_7_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_7_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser8 = new() {
            Email = Environment.GetEnvironmentVariable("USER_8_EMAIL")!.Trim().ToLowerInvariant(),
            Password = Environment.GetEnvironmentVariable("USER_8_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_8_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser9 = new() {
            Email = Environment.GetEnvironmentVariable("USER_9_EMAIL")!.Trim().ToLowerInvariant(),
            Password = Environment.GetEnvironmentVariable("USER_9_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_9_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser10 = new() {
            Email = Environment.GetEnvironmentVariable("USER_10_EMAIL")!.Trim().ToLowerInvariant(),
            Password = Environment.GetEnvironmentVariable("USER_10_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_10_NAME")!,
            Roles = [UserRole.User.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser11 = new() {
            Email = Environment.GetEnvironmentVariable("USER_11_EMAIL")!.Trim().ToLowerInvariant(),
            Password = Environment.GetEnvironmentVariable("USER_11_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_11_NAME")!,
            Roles = [UserRole.Admin.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser12 = new() {
            Email = Environment.GetEnvironmentVariable("USER_12_EMAIL")!.Trim().ToLowerInvariant(),
            Password = Environment.GetEnvironmentVariable("USER_12_PASS_HASH")!,
            Name = Environment.GetEnvironmentVariable("USER_12_NAME")!,
            Roles = [UserRole.Admin.GetDisplayName()],
            Id = Guid.CreateVersion7(),
            Created = DateTimeOffset.UtcNow
          };
          User seedUser13 = new() {
            Email = Environment.GetEnvironmentVariable("USER_13_EMAIL")!.Trim().ToLowerInvariant(),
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

  // Seed MUNICIPALITY datasrc
  public static WebApplication SeedMunicipality(this WebApplication api) {
    using (var scope = api.Services.CreateScope()) {
      using var ctx = scope.ServiceProvider.GetRequiredService<SessionContext>();

      try {
        // ctx.Database.EnsureCreated();
        Municipality? anyMunicipality = ctx.Municipalities.FirstOrDefault();

        if (anyMunicipality == null) {
          using var reader = CsvReader.FromFile("Database/Municipalities_ES.csv", _csvReadOptions);
          List<Municipality> municipalities = [];

          // 1. CSV read + Model
          try {
            foreach (var csv in reader.GetRecords<CsvMunicipality>()) {
              Municipality municipality = new() {
                CodeState = csv.CodeState,
                CodeCounty = csv.CodeCounty, // admin 1
                CodeMunicipality = csv.CodeMunicipality, // admin 2
                CodeControl = csv.CodeControl,
                Name = csv.Name,
                Lat = csv.Lat,
                Lon = csv.Lon,
                Clima = Utils.Enums.CheckClimaSerialized(csv.Clima),
                Seasons = [.. csv.Seasons.Split(',').Select(Utils.Enums.CheckSeasonSerialized)],
                Country = Utils.Enums.CheckCountryIsoSerialized(csv.Country),
                //
                Id = Guid.CreateVersion7(),
                Created = DateTimeOffset.UtcNow
              };

              municipalities.Add(municipality);
            }

          }
          catch (CsvFormatException e) {
            Console.WriteLine($"{e.Message} (record {e.RecordNumber}, byte {e.ByteOffset})");
            throw;
          }

          // 2. Model save to DB
          ctx.Municipalities.AddRange(municipalities);
          ctx.SaveChanges();
        }
      }
      catch (Exception) {
        throw;
      }

      return api;
    }
  }

  // Seed VERNACULAR datasrc
  public static WebApplication SeedVernacular(this WebApplication api) {
    using (var scope = api.Services.CreateScope()) {
      using var ctx = scope.ServiceProvider.GetRequiredService<SessionContext>();

      try {
        // ctx.Database.EnsureCreated();
        Vernacular? anyVernacular = ctx.Vernaculars.FirstOrDefault();

        if (anyVernacular == null) {
          using var reader = CsvReader.FromFile("Database/Vernacular.csv", _csvReadOptions);
          List<Vernacular> vernaculars = [];

          // 1. CSV read + Model
          try {
            foreach (var csv in reader.GetRecords<CsvVernacular>()) {
              Vernacular vernacular = new() {
                // CropId = Guid.Empty, // FIXME: ???
                Species = csv.Species,
                VernacularName = csv.Name,
                Cultivar = csv.Cultivar,
                Locale = Utils.Enums.CheckCountryIsoSerialized(csv.Locale),
                //
                Id = Guid.CreateVersion7(),
                Created = DateTimeOffset.UtcNow
              };

              vernaculars.Add(vernacular);
            }

          }
          catch (CsvFormatException e) {
            Console.WriteLine($"{e.Message} (record {e.RecordNumber}, byte {e.ByteOffset})");
            throw;
          }

          // 2. Model save to DB
          ctx.Vernaculars.AddRange(vernaculars);
          ctx.SaveChanges();
        }
      }
      catch (Exception) {
        throw;
      }

      return api;
    }
  }

  // Seed CROP datasrc
  public static WebApplication SeedCrop(this WebApplication api) {
    using (var scope = api.Services.CreateScope()) {
      using var ctx = scope.ServiceProvider.GetRequiredService<SessionContext>();

      try {
        // ctx.Database.EnsureCreated();
        Crop? anyCrop = ctx.Crops.FirstOrDefault();

        if (anyCrop == null) {
          using var reader = CsvReader.FromFile("Database/Crops.csv", _csvReadOptions);
          List<Crop> crops = [];

          // 1. CSV read + Model
          try {
            foreach (var csv in reader.GetRecords<CsvCrop>()) {
              var relatedVernaculars = ctx.Vernaculars
                .Where(v => v.Species == csv.Species)
                .Select(v => v)
                .ToList();

              Crop crop = new() {
                Vernaculars = relatedVernaculars, // FIXME: many to many
                // VernacularId = Guid.Empty, // FK FIXME: unnused
                // AgendaId = Guid.Empty, // FIXME: ???
                Species = csv.Species,
                Kc = csv.Kc,
                Clima = Utils.Enums.CheckClimaSerialized(csv.Clima),
                DaysToHarvest = csv.DaysToHarvest,
                Irrigation = csv.Irrigation,
                SeedingSeason = Utils.Enums.CheckSeasonSerialized(csv.SeedingSeason),
                SeedingInit = Utils.Enums.CheckMonthSerialized(csv.SeedingInit),
                SeedingEnd = Utils.Enums.CheckMonthSerialized(csv.SeedingEnd),
                HasSeedBed = csv.HasSeedBed,
                HasThinning = csv.HasThinning,
                HarvestSeason = Utils.Enums.CheckSeasonSerialized(csv.HarvestSeason),
                HarvestInit = Utils.Enums.CheckMonthSerialized(csv.HarvestInit),
                HarvestEnd = Utils.Enums.CheckMonthSerialized(csv.HarvestEnd),
                //
                Id = Guid.CreateVersion7(),
                Created = DateTimeOffset.UtcNow
              };

              crops.Add(crop);
            }

          }
          catch (CsvFormatException e) {
            Console.WriteLine($"{e.Message} (record {e.RecordNumber}, byte {e.ByteOffset})");
            throw;
          }

          // 2. Model save to DB
          ctx.Crops.AddRange(crops);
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
