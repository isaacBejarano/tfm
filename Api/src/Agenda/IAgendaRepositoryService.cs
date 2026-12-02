namespace Api.Interfaces;

// Destructive C*UD ops require validated 'payload' DTO!

public interface IAgendaRepositoryService {
  // POST "agendas/" <- New
  public Agenda? Create(Agenda agenda);

  // GET "agendas/" <- List
  public IEnumerable<Agenda> ReadAllByUserId(Guid id); // user ID

  // GET "agendas/:id" <- Agenda Vista
  public Agenda? ReadByUserId(Guid userId, Guid id); // agenda ID

  // DELETE agendas/:id
  public bool DeleteHard(Guid id); // agenda ID

  // AUX
  public Agenda? ReadById(Guid id); // agenda ID
}


// REST resources
////

// Create (new record)          -> POST   /api/agendas

// Read (list of records)       -> GET    /api/agendas
// Read (record by ID)          -> GET    /api/agendas/:id

// Update (record by ID)        -> PATCH  /api/agendas/:id
// Replace (record by ID)       -> PUT    /api/agendas/:id

// Delete (Hard) (record by ID) -> DELETE /api/agendas/:id
// Delete (Soft) (record by ID) -> PATCH  /api/agendas/:id
