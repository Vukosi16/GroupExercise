using GroupExercise.DTOs.Skill;
using GroupExercise.Infrastructure;
using GroupExercise.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GroupExercise.Presentaion.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SkillController : ControllerBase
    {
        private readonly ISkillService _skillService;
        public SkillController(ISkillService skillService)
        {
            _skillService = skillService;
        }

        [HttpGet("Skills-Created-LastYear")]
        public async Task<IActionResult> GetCreatedLastYear()
        {
            try
            {
                var result = await _skillService.GetCreatedSkillsLastYearAsync();
                if (result != null)
                {
                    return Ok(result);
                }
                else
                {
                    return NotFound();
                }
            }catch (Exception ex)
            {
                Console.WriteLine("Error:", ex);
                return BadRequest();
            } 
        }

        [HttpPost("Create-Skill")]
        public async Task<IActionResult> CreateSkill(CreateSkillDTO dto)
        {
            try
            {
                var skill = await _skillService.CreateSkillAsync(dto);

                if (skill != null)
                {
                    return Ok(skill);
                }
                else
                {
                    return NotFound();
                }
            }catch (Exception ex)
            {
                Console.WriteLine("Error:", ex);
                return BadRequest();
            }
        }

    }

}
