namespace Api.Interfaces;

// Destructive C*UD ops require validated 'payload' DTO!

public interface ICropRepositoryService {
  // GET "crops/"
  public IEnumerable<Crop> ReadAll();
}

public interface IVernacularRepositoryService {
  public IEnumerable<Vernacular> ReadAll();
}


// REST resources
////

// Create (new record)          -> POST   /api/crops

// Read (list of records)       -> GET    /api/crops
// Read (record by ID)          -> GET    /api/crops/:id

// Update (record by ID)        -> PATCH  /api/crops/:id
// Replace (record by ID)       -> PUT    /api/crops/:id

// Delete (Hard) (record by ID) -> DELETE /api/crops/:id
// Delete (Soft) (record by ID) -> PATCH  /api/crops/:id
