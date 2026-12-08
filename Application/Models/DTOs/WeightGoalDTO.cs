using Domain.Entities;

namespace Application.Models.DTOs
{
    public class WeightGoalDTO
    {
        public WeightGoalDTO() { }
        public WeightGoalDTO(WeightGoal g)
        {
            Id = g.Id;
            Name = g.Name;
        }
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
