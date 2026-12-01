using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkoutTracker_FinalApi.DTOs;
using WorkoutTracker_FinalApi.Services;

namespace WorkoutTracker_FinalApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class WorkoutsController : ControllerBase
    {
        private readonly IWorkoutService _workoutService;

        public WorkoutsController(IWorkoutService workoutService)
        {
            _workoutService = workoutService;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.Parse(userIdClaim!);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? categoryId, [FromQuery] string? search)
        {
            var workouts = await _workoutService.GetAllForUserAsync(GetUserId(), categoryId, search);
            return Ok(workouts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _workoutService.GetByIdForUserAsync(id, GetUserId());
            if (result.StatusCode == 404) return NotFound(new { message = result.Error });
            if (result.StatusCode == 403) return StatusCode(403, new { message = result.Error });

            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateWorkoutDto dto)
        {
            var result = await _workoutService.CreateAsync(dto, GetUserId());
            if (result.StatusCode == 400) return BadRequest(new { message = result.Error });

            return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateWorkoutDto dto)
        {
            var result = await _workoutService.UpdateAsync(id, dto, GetUserId());
            if (result.StatusCode == 404) return NotFound(new { message = result.Error });
            if (result.StatusCode == 403) return StatusCode(403, new { message = result.Error });
            if (result.StatusCode == 400) return BadRequest(new { message = result.Error });

            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _workoutService.DeleteAsync(id, GetUserId());
            if (result.StatusCode == 404) return NotFound(new { message = result.Error });
            if (result.StatusCode == 403) return StatusCode(403, new { message = result.Error });

            return NoContent();
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var stats = await _workoutService.GetStatsForUserAsync(GetUserId());
            return Ok(stats);
        }
    }
}