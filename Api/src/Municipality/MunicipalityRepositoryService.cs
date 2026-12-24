namespace Api.Repositories;


public sealed class MunicipalityRepositoryService(
  SessionContext _ctx // DI
) : IMunicipalityRepositoryService {
  // GET "municipalities/"
  public IEnumerable<Municipality> ReadAll() {
    return _ctx.Municipalities.OrderBy(m => m.Name);
  }

  public Municipality? ReadById(Guid id) {
    return _ctx.Municipalities.Find(id);
  }
}

// NOTE: 'Find(id)' searches PK in cached ctx. If not found, then retrieves from DB
