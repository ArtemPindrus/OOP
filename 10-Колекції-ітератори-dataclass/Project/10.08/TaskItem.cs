namespace Project;

public record TaskItem {
    public string Title { get; init; }
    public Priority Priority { get; init; }
    public Status Status { get; set; }

    public TaskItem(string title, Priority priority, Status status = Status.Todo) {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title must not be empty");

        Title = title;
        Priority = priority;
        Status = status;
    }

    /// <summary>
    /// Advance task to the next stage.
    /// Todo -> doing -> done.
    /// </summary>
    /// <exception cref="InvalidOperationException">Task is already done.</exception>
    public void Advance() =>
        Status = Status switch {
            Status.Todo => Status.Doing,
            Status.Doing => Status.Done,
            Status.Done => throw new InvalidOperationException($"Task '{Title}' is already done"),
            _ => throw new InvalidOperationException("Unknown status")
        };
}
