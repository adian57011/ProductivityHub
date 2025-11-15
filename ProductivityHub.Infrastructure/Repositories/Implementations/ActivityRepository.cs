using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProductivityHub.Infrastructure.Contexts;
using ProductivityHub.Infrastructure.Entities;
using ProductivityHub.Infrastructure.Repositories.Interfaces;

namespace ProductivityHub.Infrastructure.Repositories.Implementations
{
    public class ActivityRepository : IActivityRepository
    {
        private readonly ProductivityHubContext _context;
        private readonly ILogger<ActivityRepository> _log;

        public ActivityRepository(ProductivityHubContext context, ILogger<ActivityRepository> log)
        {
            _context = context;
            _log = log;
        }

        // all task loaded here in the bloody memory //
        public async Task<IEnumerable<Activity>> Get()
        {
            try
            {
                var list = await _context.Activities
                                        .AsNoTracking()
                                        .ToListAsync();
                return list;
            }
            catch (Exception ex)
            {
                _log.LogError($"Exception occurred: {ex.Message}");
                return null;
            }
        }

        public async Task<IEnumerable<Activity>> GetCompletedActivity()
        {
            try
            {
                IQueryable<Activity> query =  _context.Activities
                                                           .AsNoTracking()
                                                           .Where(x => x.Status == true)
                                                           .AsQueryable<Activity>();

                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                _log.LogError($"Exception occurred: {ex.Message}");
                return null;
            }
        }

        public async Task<IEnumerable<Activity>> GetUncompleteActivity()
        {
            try
            {
                IQueryable<Activity> query = _context.Activities
                                                     .AsNoTracking()
                                                     .Where(x => x.Status == false)
                                                     .AsQueryable<Activity>();
                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                _log.LogError($"Exception occurred: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> CompleteActivity(int id)
        {
            try
            {
                var entity = await _context.Activities
                                          .FirstOrDefaultAsync(x => x.Id == id);

                entity.Status = true;
                entity.CompletedOn = DateTime.Now;

                return await _context.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                _log.LogError($"Exception occurred: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> Create(Activity entity)
        {
            try
            {
                await _context.Activities.AddAsync(entity);
                return await _context.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                _log.LogError($"Exception occurred: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> Update(Activity entity)
        {
            try
            {
                _context.Activities.Update(entity);
                return await _context.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                _log.LogError($"Exception occurred: {ex.Message}");
                return false;
            }

        }


    }
}
