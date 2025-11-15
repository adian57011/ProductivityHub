using Microsoft.AspNetCore.Mvc;
using ProductivityHub.Service.DTOs;
using ProductivityHub.Service.Services.Interfaces;

namespace ProductivityHub.Api.Controllers
{
    [Route("api/")]
    [ApiController]
    public class ActivityController : ControllerBase
    {
        private readonly IActivityService _activity;
        private readonly ILogger<ActivityController> _log;

        public ActivityController(IActivityService activity, ILogger<ActivityController> log)
        {
            _activity = activity;
            _log = log;
        }


        [HttpGet("complete-task")]
        public async Task<IActionResult> GetCompletedTask()
        {
            try
            {
                var tasks = await _activity.GetCompletedActivitiesAsync();

                if (tasks != null)
                {
                    return Ok(new
                    {
                        status = "success",
                        data = tasks
                    });
                }
                else
                {
                    return StatusCode(200, new
                    {
                        status = "no-data",
                        data = ""
                    });
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = "failed",
                    msg = $"{ex.Message}",
                    data = ""
                });
            }
        }

        [HttpGet("incomplete-task")]
        public async Task<IActionResult> GetInCompletedTask()
        {
            try
            {
                var tasks = await _activity.GetUncompletedActivity();

                if (tasks != null)
                {
                    return Ok(new
                    {
                        status = "success",
                        data = tasks
                    });
                }
                else
                {
                    return StatusCode(200, new
                    {
                        status = "no-data",
                        data = ""
                    });
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = "failed",
                    msg = $"{ex.Message}",
                    data = ""
                });
            }
        }

        [HttpPost("create-task")]
        public async Task<IActionResult> CreateTask([FromBody] ActivityModel model)
        {
            try
            {
                if (string.IsNullOrEmpty(model.ActivityName))
                {
                    return BadRequest("Invalid body");
                }

                var res = await _activity.CreateActivityAsync(new ActivityDTO
                {
                    ActivityName = model.ActivityName                   
                });

                return Ok(new
                {
                    status = res ? "success" : "failed",
                    msg = res ? "Activity Created" : "Acitivity Creation failed"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = "failed",
                    message = $"{ex.Message}",
                });
            }
        }
    }
}
