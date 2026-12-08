using Application.Models;
using Application.Models.DTOs;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class DictionariesService
    {
        private readonly IDictionariesRepository _DRepository;
        public DictionariesService(IDictionariesRepository DRepository)
        {
            _DRepository = DRepository;
        }
        public async Task<UpdateCaloriesDictionaries> GetUpdateCaloriesDictionariesAsync()
        {
            var genders = await GetGendersAsync();
            var levels = await GetActivityLevelsAsync();
            var goals = await GetWeightGoalsAsync();

            return new UpdateCaloriesDictionaries
            {
                Genders = genders,
                ActivityLevels = levels,
                WeightGoals = goals
            };
        }
        public async Task<IEnumerable<GenderDTO>> GetGendersAsync()
        {
            var genders = await _DRepository.GetGendersAsync();
            return genders.Select(g => new GenderDTO(g));
        }
        public async Task<IEnumerable<ActivityLevelDTO>> GetActivityLevelsAsync()
        {
            var levels = await _DRepository.GetActivityLevelsAsync();
            return levels.Select(l => new ActivityLevelDTO(l));
        }
        public async Task<IEnumerable<WeightGoalDTO>> GetWeightGoalsAsync()
        {
            var goals = await _DRepository.GetWeightGoalsAsync();
            return goals.Select(g => new WeightGoalDTO(g));
        }
    }
}
