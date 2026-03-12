namespace TaskTrackerAPI.Repositories;

using TaskTrackerAPI.Models;
using System.Collections.Concurrent;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly ConcurrentDictionary<Guid, BaseTask> _tasks = new();

    public IEnumerable<BaseTask> GetAll() => _tasks.Values;

    public BaseTask? GetById(Guid id) => _tasks.TryGetValue(id, out var task) ? task : null;

    public void Add(BaseTask task)
    {
        _tasks.TryAdd(task.Id, task);
    }

    public void Update(BaseTask task)
    {
        _tasks[task.Id] = task;
    }
}
