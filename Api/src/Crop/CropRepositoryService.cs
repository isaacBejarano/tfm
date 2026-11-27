namespace Api.Repositories;


public class CropRepositoryService(
  SessionContext _ctx // DI
) : ICropRepositoryService {
  // GET "municipalities/"
  public IEnumerable<Crop> ReadAll() {
    return _ctx.Crops.OrderBy(c => c.Species);
  }
}

// NOTE: 'Find(id)' searches PK in cached ctx. If not found, then retrieves from DB
