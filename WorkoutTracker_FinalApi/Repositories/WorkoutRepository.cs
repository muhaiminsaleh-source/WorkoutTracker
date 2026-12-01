using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker_FinalApi.Data;
using WorkoutTracker_FinalApi.DTOs;
using WorkoutTracker_FinalApi.Models;

namespace WorkoutTracker_FinalApi.Repositories
{
    public interface IWorkoutRepository
    {
        Task<List<Workout>> GetAllByUserIdAsync(int userId, int? categoryId, string? search);
        Task<Workout?> GetByIdAsync(int id);
        Task<Workout> AddAsync(Workout workout);
        Task UpdateAsync(Workout workout);
        Task DeleteAsync(Workout workout);
        Task<List<WorkoutStatsDto>> GetStatsByUserIdAsync(int userId);
    }

    public class WorkoutRepository : IWorkoutRepository
    {
        private readonly AppDbContext _context;

        public WorkoutRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Workout>> GetAllByUserIdAsync(int userId, int? categoryId, string? search)
        {
            var query = _context.Workouts
                .Include(w => w.Category)
                .Where(w => w.UserId == userId)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(w => w.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(w => w.ExerciseName.Contains(search));
            }

            return await query.OrderByDescending(w => w.Date).ToListAsync();
        }

        public async Task<Workout?> GetByIdAsync(int id)
        {
            return await _context.Workouts
                .Include(w => w.Category)
                .FirstOrDefaultAsync(w => w.Id == id);
        }

        public async Task<Workout> AddAsync(Workout workout)
        {
            _context.Workouts.Add(workout);
            await _context.SaveChangesAsync();
            return (await GetByIdAsync(workout.Id))!;
        }

        public async Task UpdateAsync(Workout workout)
        {
            _context.Workouts.Update(workout);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Workout workout)
        {
            _context.Workouts.Remove(workout);
            await _context.SaveChangesAsync();
        }

        public async Task<List<WorkoutStatsDto>> GetStatsByUserIdAsync(int userId)
        {
            return await _context.Workouts
                .Include(w => w.Category)
                .Where(w => w.UserId == userId)
                .GroupBy(w => w.Category!.Name)
                .Select(g => new WorkoutStatsDto
                {
                    CategoryName = g.Key,
                    TotalWorkouts = g.Count(),
                    TotalMinutes = g.Sum(w => w.DurationMinutes)
                })
                .ToListAsync();
        }
    }
}