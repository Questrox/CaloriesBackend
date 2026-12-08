using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models
{
    public class UpdateCalorieProfileDTO
    {
        public DateTime BirthDate { get; set; }

        public int Height { get; set; }

        public decimal Weight { get; set; }

        public int WeightGoalId { get; set; }

        public int ActivityLevelId { get; set; }

        public int GenderId { get; set; }
    }
}
