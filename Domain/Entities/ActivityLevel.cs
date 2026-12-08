using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public enum ActivityLevelEnum
    {
        Sedentary = 1,
        Light = 2,
        Moderate = 3,
        High = 4,
        VeryHigh = 5
    }
    public class ActivityLevel
    {
        public ActivityLevel()
        {
            Users = new HashSet<User>();
        }
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public double Coefficient { get; set; }
        public virtual ICollection<User> Users { get; set; }
    }
}
