namespace TaskTrackerAPI.Repositories;

using TaskTrackerAPI.Models;

public interface ITaskRepository
{
    IEnumerable<BaseTask> GetAll();
    BaseTask? GetById(Guid id);
    void Add(BaseTask task);
    void Update(BaseTask task);
}
