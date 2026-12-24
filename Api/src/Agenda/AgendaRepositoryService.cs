using Microsoft.EntityFrameworkCore;

namespace Api.Repositories;


public sealed class AgendaRepositoryService(
  SessionContext _ctx // DI
) : IAgendaRepositoryService {

  // POST "/agendas"
  public Agenda? Create(Agenda agenda) {
    ArgumentNullException.ThrowIfNull(agenda);
    var tracked = _ctx.Agendas.Add(agenda);
    return _ctx.SaveChanges() > 0 ? tracked.Entity : null; // affectedRows ~1
  }

  // GET "/agendas"
  public IEnumerable<Agenda> ReadAllByUserId(Guid userId) {
    return _ctx.Agendas.Where(a => a.UserId == userId).OrderByDescending(a => a.Created);
  }

  // GET "/agendas/:id"
  public Agenda? ReadByUserId(Guid userId, Guid id) {
    return _ctx.Agendas
      .Include(a => a.Municipality)
      .Include(a => a.Crops)
      .ThenInclude(crop => crop.Vernaculars) // only if Crop included!
      .FirstOrDefault(a => a.UserId == userId && a.Id == id);
  }

  // DELETE "/agendas/:id"
  public bool DeleteHard(Guid id) {
    Agenda? agenda = ReadById(id);
    if (agenda == null) return false;

    _ctx.Agendas.Remove(agenda);
    return _ctx.SaveChanges() > 0; // affectedRows ~1
  }

  //  AUX
  public Agenda? ReadById(Guid id) {
    return _ctx.Agendas.Find(id);
  }
}

// NOTE: 'Find(id)' searches PK in cached ctx. If not found, then retrieves from DB
