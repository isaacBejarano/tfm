namespace Api.Repositories;


public class MunicipalityRepositoryService(
  SessionContext _ctx // DI
) : IMunicipalityRepositoryService {
  // GET "municipalities/"
  public IEnumerable<Municipality> ReadAll() {
    return _ctx.Municipalities.OrderBy(m => m.Name);
  }
}

// NOTE: 'Find(id)' searches PK in cached ctx. If not found, then retrieves from DB
