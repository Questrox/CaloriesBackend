using Application.Models;
using Domain.Entities;

namespace Application.DTOs
{
    public class UserDTO
    {
        public UserDTO() { }
        public UserDTO(User u)
        {
            Id = u.Id;
            FullName = u.FullName;
            MealPlanStart = u.MealPlanStart;
            MealPlanId = u.MealPlanId;
            MealPlan = u.MealPlan != null ? new MealPlanDTO(u.MealPlan) : null;
            BirthDate = u.BirthDate;
            Height = u.Height;
            Weight = u.Weight;
            WeightGoalId = u.WeightGoalId;
            WeightGoal = u.WeightGoal != null ? new WeightGoalDTO(u.WeightGoal) : null;
            ActivityLevelId = u.ActivityLevelId;
            ActivityLevel = u.ActivityLevel != null ? new ActivityLevelDTO(u.ActivityLevel) : null;
            GenderId = u.GenderId;
            Gender = u.Gender != null ? new GenderDTO(u.Gender) : null;
            CalorieGoal = u.CalorieGoal;
            Food = u.Food.Select(f => new FoodDTO(f)).ToList();
            FoodEntry = u.FoodEntry.Select(fe => new FoodEntryDTO(fe)).ToList();
            WaterEntry = u.WaterEntry.Select(we => new WaterEntryDTO(we)).ToList();
        }

        public string Id { get; set; }
        public string FullName { get; set; }
        public DateTime MealPlanStart { get; set; }
        public int? MealPlanId { get; set; }
        public MealPlanDTO? MealPlan { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? Height { get; set; }
        public decimal? Weight { get; set; }
        public int? WeightGoalId { get; set; }
        public WeightGoalDTO? WeightGoal { get; set; }
        public int? ActivityLevelId { get; set; }
        public ActivityLevelDTO? ActivityLevel { get; set; }
        public int? GenderId { get; set; }
        public GenderDTO? Gender { get; set; }
        public int? CalorieGoal { get; set; }
        public ICollection<FoodDTO>? Food { get; set; }
        public ICollection<FoodEntryDTO>? FoodEntry { get; set; }
        public ICollection<WaterEntryDTO>? WaterEntry { get; set; }
    }
}