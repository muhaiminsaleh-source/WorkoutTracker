using System;
using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker_FinalApi.DTOs
{
    public class WorkoutDto
    {
        public int Id { get; set; }
        public string ExerciseName { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public DateTime Date { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int UserId { get; set; }
    }

    public class CreateWorkoutDto
    {
        [Required]
        [MaxLength(100)]
        public string ExerciseName { get; set; } = string.Empty;

        [Range(1, 300)]
        public int DurationMinutes { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        public DateTime? Date { get; set; }
    }

    public class UpdateWorkoutDto
    {
        [Required]
        [MaxLength(100)]
        public string ExerciseName { get; set; } = string.Empty;

        [Range(1, 300)]
        public int DurationMinutes { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        public DateTime? Date { get; set; }
    }

    public class WorkoutStatsDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public int TotalWorkouts { get; set; }
        public int TotalMinutes { get; set; }
    }
}