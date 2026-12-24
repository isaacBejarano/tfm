using Microsoft.EntityFrameworkCore;

namespace Api.Repositories;


public sealed class CropRepositoryService(
  SessionContext _ctx // DI
) : ICropRepositoryService {
  // GET "crops/"
  public IEnumerable<Crop> ReadAll() {
    return _ctx.Crops
      .Include(c => c.Vernaculars)
      .Include(c => c.Agendas)
      .OrderBy(c => c.Species);
  }
}

// NOTE: 'Find(id)' searches PK in cached ctx. If not found, then retrieves from DB
