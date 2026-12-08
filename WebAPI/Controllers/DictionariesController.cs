using Application.Models;
using Application.Models.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DictionariesController(DictionariesService _dictionariesService) : ControllerBase
    {
        [HttpGet("[action]")]
        public async Task<ActionResult<UpdateCaloriesDictionaries>> GetUpdateCaloriesDictionaries()
        {
            var result = await _dictionariesService.GetUpdateCaloriesDictionariesAsync();
            return Ok(result);
        }
        [HttpGet("[action]")]
        public async Task<ActionResult<IEnumerable<GenderDTO>>> GetGenders()
        {
            var genders = await _dictionariesService.GetGendersAsync();
            return Ok(genders);
        }
        [HttpGet("[action]")]
        public async Task<ActionResult<IEnumerable<ActivityLevelDTO>>> GetActivityLevels()
        {
            var levels = await _dictionariesService.GetActivityLevelsAsync();
            return Ok(levels);
        }
        [HttpGet("[action]")]
        public async Task<ActionResult<IEnumerable<WeightGoalDTO>>> GetWeightGoals()
        {
            var goals = await _dictionariesService.GetWeightGoalsAsync();
            return Ok(goals);
        }
    }
}
