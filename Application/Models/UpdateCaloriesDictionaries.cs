using Application.Models.DTOs;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models
{
    public class UpdateCaloriesDictionaries
    {
        public IEnumerable<GenderDTO> Genders { get; set; }
        public IEnumerable<ActivityLevelDTO> ActivityLevels { get; set; }
        public IEnumerable<WeightGoalDTO> WeightGoals { get; set; }
    }
}
