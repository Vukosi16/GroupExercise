using GroupExercise.DTOs.Course;
using GroupExercise.Services;
using GroupExercise.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GroupExercise.Presentaion.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;
        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet("Get-Approved-Course")]
        public async Task<IActionResult> GetApprovedCourse()
        {
            try
            {
                var result = await _courseService.GetListApprovedCourseAsync();
                if (result != null)
                {
                    return Ok(result);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error:", ex);
                return BadRequest();
            }
        }

        [HttpPut("Update-Course")]
        public async Task<IActionResult> UpdateCourseAsync(UpdateCourseDTO dto)
        {
            try
            {
                var skill = await _courseService.UpdateCourseAsync(dto);

                if (skill != null)
                {
                    return Ok(skill);
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error:", ex);
                return BadRequest();
            }
        }
    }
}
