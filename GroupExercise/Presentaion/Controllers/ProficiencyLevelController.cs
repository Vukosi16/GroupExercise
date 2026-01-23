using GroupExercise.Domain.Entities;
using GroupExercise.Services;
using GroupExercise.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GroupExercise.Presentaion.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProficiencyLevelServiceController : ControllerBase
    {
        private readonly IProficiencyLevelService _proficiencyLevelService;
        public ProficiencyLevelServiceController(IProficiencyLevelService proficiencyLevelService)
        {
            _proficiencyLevelService = proficiencyLevelService;
        }

        [HttpGet("Get-Active-Proficiency-Levels")]
        public async Task<IActionResult> GetActiveProficiencyLevels()
        {
            try
            {
                var result = await _proficiencyLevelService.GetAllActiveAsync();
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
                return BadRequest();
            }
        }

        [HttpDelete("Delete-Proficiency-Level")]
        public async Task<IActionResult> DeleteProficiencyLevel(Guid key)
        {
            try
            {
                var result = await _proficiencyLevelService.DeleteAsync(key);
                if (result == false)
                {
                    return Ok(result);
                }
                else
                {
                    return NotFound();
                }

            }catch (Exception ex)
            {
                return BadRequest();
            }
        }
    }
}
