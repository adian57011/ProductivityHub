using Microsoft.Extensions.Logging;
using ProductivityHub.CommonUtility.Utility.Interface;
using ProductivityHub.Infrastructure.Entities;
using ProductivityHub.Infrastructure.Repositories.Interfaces;
using ProductivityHub.Service.DTOs;
using ProductivityHub.Service.Services.Interfaces;

namespace ProductivityHub.Service.Services.Implementations
{
    public class ActivityService : IActivityService
    {
        private readonly IActivityRepository _repo;
        private readonly ILogger<ActivityService> _log;
        private readonly IObjectMapper _map;

        public ActivityService(IActivityRepository repo, ILogger<ActivityService> log, IObjectMapper map)
        {
            _repo = repo;
            _log = log;
            _map = map;
        }


        public async Task<bool> CreateActivityAsync(ActivityDTO dto)
        {
            try
            {
                var entity = _map.Map<ActivityDTO, Activity>(dto);

                if (entity != null)
                {
                    return await _repo.Create(entity);
                }

                return false;
            }
            catch (Exception ex)
            {
                _log.LogError($"Exception occurred: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> CompleteTaskAsync(int id)
        {
            try
            {
                return await _repo.CompleteActivity(id);
            }
            catch (Exception ex)
            {
                _log.LogError($"Exception occurred: {ex.Message}");
                return false;
            }
        }

        public async Task<IEnumerable<ActivityDTO>> GetCompletedActivitiesAsync()
        {
            try
            {
                var entities =  await _repo.GetCompletedActivity();

                var dtos = _map.MapList<Activity, ActivityDTO>(entities);

                return dtos;
            }
            catch (Exception ex)
            {
                _log.LogError($"Exception occurred: {ex.Message}");
                return null;
            }
        }

        public async Task<IEnumerable<ActivityDTO>> GetUncompletedActivity()
        {
            try
            {
                var entities = await _repo.GetUncompleteActivity();

                var dtos = _map.MapList<Activity, ActivityDTO>(entities);

                return dtos;
            }
            catch (Exception ex)
            {
                _log.LogError($"Exception occurred: {ex.Message}");
                return null;
            }
        }



    }
}
