using ProductivityHub.Service.DTOs;

namespace ProductivityHub.Service.Services.Interfaces
{
    public interface IActivityService
    {
        Task<bool> CompleteTaskAsync(int id);
        Task<bool> CreateActivityAsync(ActivityDTO dto);
        Task<IEnumerable<ActivityDTO>> GetCompletedActivitiesAsync();
        Task<IEnumerable<ActivityDTO>> GetUncompletedActivity();
    }
}
