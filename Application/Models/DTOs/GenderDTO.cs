using Domain.Entities;

namespace Application.Models.DTOs
{
    public class GenderDTO
    {
        public GenderDTO() { }
        public GenderDTO(Gender g)
        {
            Id = g.Id;
            Name = g.Name;
        }
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
