using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public enum WeightGoalEnum
    {
        Loss = 1,
        Maintain = 2,
        Gain = 3
    }
    public class WeightGoal
    {
        public WeightGoal()
        {
            Users = new HashSet<User>();
        }
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public virtual ICollection<User> Users { get; set; }
    }
}
