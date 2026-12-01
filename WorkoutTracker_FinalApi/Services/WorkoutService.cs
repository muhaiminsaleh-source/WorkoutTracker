using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkoutTracker_FinalApi.DTOs;
using WorkoutTracker_FinalApi.Models;
using WorkoutTracker_FinalApi.Repositories;

namespace WorkoutTracker_FinalApi.Services
{
    public interface IWorkoutService
    {
        Task<List<WorkoutDto>> GetAllForUserAsync(int userId, int? categoryId, string? search);
        Task<(int StatusCode, string? Error, WorkoutDto? Data)> GetByIdForUserAsync(int id, int userId);
        Task<(int StatusCode, string? Error, WorkoutDto? Data)> CreateAsync(CreateWorkoutDto dto, int userId);
        Task<(int StatusCode, string? Error, WorkoutDto? Data)> UpdateAsync(int id, UpdateWorkoutDto dto, int userId);
        Task<(int StatusCode, string? Error)> DeleteAsync(int id, int userId);
        Task<List<WorkoutStatsDto>> GetStatsForUserAsync(int userId);
    }

    public class WorkoutService : IWorkoutService
    {
        private readonly IWorkoutRepository _workoutRepository;
        private readonly ICategoryRepository _categoryRepository;

        public WorkoutService(IWorkoutRepository workoutRepository, ICategoryRepository categoryRepository)
        {
            _workoutRepository = workoutRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<List<WorkoutDto>> GetAllForUserAsync(int userId, int? categoryId, string? search)
        {
            var workouts = await _workoutRepository.GetAllByUserIdAsync(userId, categoryId, search);
            return workouts.Select(MapToDto).ToList();
        }

        public async Task<(int StatusCode, string? Error, WorkoutDto? Data)> GetByIdForUserAsync(int id, int userId)
        {
            var workout = await _workoutRepository.GetByIdAsync(id);
            if (workout == null)
            {
                return (404, "Workout not found.", null);
            }

            if (workout.UserId != userId)
            {
                return (403, "You do not have permission to access this workout.", null);
            }

            return (200, null, MapToDto(workout));
        }

        public async Task<(int StatusCode, string? Error, WorkoutDto? Data)> CreateAsync(CreateWorkoutDto dto, int userId)
        {
            var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
            if (category == null)
            {
                return (400, "Invalid CategoryId.", null);
            }

            var workout = new Workout
            {
                ExerciseName = dto.ExerciseName,
                DurationMinutes = dto.DurationMinutes,
                CategoryId = dto.CategoryId,
                Date = dto.Date ?? DateTime.UtcNow,
                UserId = userId
            };

            var created = await _workoutRepository.AddAsync(workout);
            return (201, null, MapToDto(created));
        }

        public async Task<(int StatusCode, string? Error, WorkoutDto? Data)> UpdateAsync(int id, UpdateWorkoutDto dto, int userId)
        {
            var workout = await _workoutRepository.GetByIdAsync(id);
            if (workout == null)
            {
                return (404, "Workout not found.", null);
            }

            if (workout.UserId != userId)
            {
                return (403, "You do not have permission to modify this workout.", null);
            }

            var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
            if (category == null)
            {
                return (400, "Invalid CategoryId.", null);
            }

            workout.ExerciseName = dto.ExerciseName;
            workout.DurationMinutes = dto.DurationMinutes;
            workout.CategoryId = dto.CategoryId;
            if (dto.Date.HasValue)
            {
                workout.Date = dto.Date.Value;
            }

            await _workoutRepository.UpdateAsync(workout);
            var updated = await _workoutRepository.GetByIdAsync(workout.Id);
            return (200, null, MapToDto(updated!));
        }

        public async Task<(int StatusCode, string? Error)> DeleteAsync(int id, int userId)
        {
            var workout = await _workoutRepository.GetByIdAsync(id);
            if (workout == null)
            {
                return (404, "Workout not found.");
            }

            if (workout.UserId != userId)
            {
                return (403, "You do not have permission to delete this workout.");
            }

            await _workoutRepository.DeleteAsync(workout);
            return (204, null);
        }

        public async Task<List<WorkoutStatsDto>> GetStatsForUserAsync(int userId)
        {
            return await _workoutRepository.GetStatsByUserIdAsync(userId);
        }

        private static WorkoutDto MapToDto(Workout workout)
        {
            return new WorkoutDto
            {
                Id = workout.Id,
                ExerciseName = workout.ExerciseName,
                DurationMinutes = workout.DurationMinutes,
                Date = workout.Date,
                CategoryId = workout.CategoryId,
                CategoryName = workout.Category?.Name ?? string.Empty,
                UserId = workout.UserId
            };
        }
    }
}