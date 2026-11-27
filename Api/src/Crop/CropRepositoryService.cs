namespace Api.Repositories;


public class CropRepositoryService(
  SessionContext _ctx // DI
) : ICropRepositoryService {
  // GET "crops/"
  public IEnumerable<Crop> ReadAll() {
    return _ctx.Crops.OrderBy(c => c.Species);
  }
}

public class VernacularRepositoryService(
  SessionContext _ctx // DI
) : IVernacularRepositoryService {
  public IEnumerable<Vernacular> ReadAll() {
    return _ctx.Vernaculars.OrderBy(c => c.Species);
  }
}

// NOTE: 'Find(id)' searches PK in cached ctx. If not found, then retrieves from DB
