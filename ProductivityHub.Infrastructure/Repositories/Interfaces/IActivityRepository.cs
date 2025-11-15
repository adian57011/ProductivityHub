using ProductivityHub.Infrastructure.Entities;

namespace ProductivityHub.Infrastructure.Repositories.Interfaces
{
    public interface IActivityRepository
    {
        Task<bool> CompleteActivity(int id);
        Task<bool> Create(Activity entity);
        Task<IEnumerable<Activity>> Get();
        Task<IEnumerable<Activity>> GetCompletedActivity();
        Task<IEnumerable<Activity>> GetUncompleteActivity();
        Task<bool> Update(Activity entity);
    }
}
