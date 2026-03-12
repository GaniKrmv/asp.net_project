namespace TaskTrackerAPI.Models;

public delegate void TaskCompletedEventHandler(BaseTask task);

public abstract class BaseTask
{
    public Guid Id { get; }
    public string Title { get; set; }
    public DateTime CreatedAt { get; }
    public bool IsCompleted { get; private set; }

    public event TaskCompletedEventHandler? OnTaskCompleted;

    protected BaseTask(string title)
    {
        Id = Guid.NewGuid();
        Title = title;
        CreatedAt = DateTime.UtcNow;
        IsCompleted = false;
    }

    public void CompleteTask()
    {
        if (!IsCompleted)
        {
            IsCompleted = true;
            OnTaskCompleted?.Invoke(this);
        }
    }
}
