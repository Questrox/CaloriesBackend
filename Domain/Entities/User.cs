using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using System.Text.Json.Serialization;

namespace Domain.Entities
{
    public class User : IdentityUser
    {
        public User()
        {
            Food = new HashSet<Food>();
            FoodEntry = new HashSet<FoodEntry>();
            WaterEntry = new HashSet<WaterEntry>();
        }

        public string FullName { get; set; } = null!;
        [Column(TypeName = "date")]
        public DateTime MealPlanStart { get; set; }

        public int? MealPlanId { get; set; }
        public virtual MealPlan? MealPlan { get; set; }
        [Column(TypeName = "date")]
        public DateTime? BirthDate { get; set; }
        public int? Height { get; set; } // Рост в см
        public decimal? Weight { get; set; } // Вес в кг
        public int? WeightGoalId { get; set; }
        public WeightGoal? WeightGoal { get; set; } // Похудение, поддержание, набор массы
        public int? ActivityLevelId { get; set; }
        public ActivityLevel? ActivityLevel { get; set; }
        public int? GenderId { get; set; }
        public Gender? Gender { get; set; }
        public int? CalorieGoal { get; set; } // Примерная норма калорий

        [JsonIgnore]
        public virtual ICollection<Food> Food { get; set; }
        [JsonIgnore]
        public virtual ICollection<FoodEntry> FoodEntry { get; set; }
        [JsonIgnore]
        public virtual ICollection<WaterEntry> WaterEntry { get; set; }

    }
}
