namespace Project.Tests;

public class TaskItemTests {
    [Fact]
    public void Todo_task_advances_to_Doing() {
        var task = new TaskItem("Test", Priority.Medium, Status.Todo);

        task.Advance();

        Assert.Equal(Status.Doing, task.Status);
    }

    [Fact]
    public void Doing_task_advances_to_Done() {
        var task = new TaskItem("Test", Priority.Medium, Status.Doing);

        task.Advance();

        Assert.Equal(Status.Done, task.Status);
    }

    [Fact]
    public void Cant_advance_done_task() {
        var task = new TaskItem("Test", Priority.Medium, Status.Done);

        Assert.Throws<InvalidOperationException>(task.Advance);
    }
}