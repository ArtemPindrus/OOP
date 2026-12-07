namespace Project;

public static class TaskExtensions {
    /// <summary>
    /// Filter tasks with a specified status.
    /// </summary>
    /// <returns>Tasks with a specified status.</returns>
    public static IEnumerable<TaskItem> ByStatus(this IEnumerable<TaskItem> tasks, Status status) =>
        tasks.Where(t => t.Status == status);

    /// <summary>
    /// Get first unfinished task with the highest priority.
    /// </summary>
    public static TaskItem? NextTask(this IEnumerable<TaskItem> tasks) =>
        tasks.Where(t => t.Status != Status.Done)
             .MaxBy(t => t.Priority);
}