namespace Project;

public class NotFoundException : Exception {
    public int Id { get; }
    public NotFoundException(int id) : base($"No record with id {id}") => Id = id;
}
