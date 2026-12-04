namespace Api.Interfaces;

// Destructive C*UD ops require validated 'payload' DTO!

public interface IMunicipalityRepositoryService {
  // GET "municipalities/"
  public IEnumerable<Municipality> ReadAll();

  public Municipality? ReadById(Guid id); // Municipality ID
}


// REST resources
////

// Create (new record)          -> POST   /api/municipalities

// Read (list of records)       -> GET    /api/municipalities
// Read (record by ID)          -> GET    /api/municipalities/:id

// Update (record by ID)        -> PATCH  /api/municipalities/:id
// Replace (record by ID)       -> PUT    /api/municipalities/:id

// Delete (Hard) (record by ID) -> DELETE /api/municipalities/:id
// Delete (Soft) (record by ID) -> PATCH  /api/municipalities/:id
