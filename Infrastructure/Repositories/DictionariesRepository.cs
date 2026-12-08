using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class DictionariesRepository(CaloriesDb _db) : IDictionariesRepository
    {
        public async Task<IEnumerable<Gender>> GetGendersAsync()
        {
            return await _db.Genders.ToListAsync();
        }
        public async Task<IEnumerable<ActivityLevel>> GetActivityLevelsAsync()
        {
            return await _db.ActivityLevels.ToListAsync();
        }
        public async Task<IEnumerable<WeightGoal>> GetWeightGoalsAsync()
        {
            return await _db.WeightGoals.ToListAsync();
        }
    }
}
