using Domain.Entities;

namespace Application.Models.DTOs
{
    public class ActivityLevelDTO
    {
        public ActivityLevelDTO() { }
        public ActivityLevelDTO(ActivityLevel level)
        {
            Id = level.Id;
            Name = level.Name;
        }
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
