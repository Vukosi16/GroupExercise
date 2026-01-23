using GroupExercise.DTOs.Course;
using GroupExercise.Infrastructure;
using GroupExercise.Services.Interfaces;
using GroupExercise.Services.Mapping;
using Microsoft.EntityFrameworkCore;

namespace GroupExercise.Services
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _dbContext;
       public async Task<IEnumerable<CourseDTO>> GetListApprovedCourseAsync()
        {
            try
            {
                var list = await _dbContext.Courses.Where(
                     c => 
                     c.RecordStatusId == 1 &&
                     c.IsAssessment == false &&
                     int.Parse(c.NQFLevel) > 4
                ).ToListAsync();

                return list.Select(c => c.ToDto());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error", ex);
                throw;
            }
        }
        public async Task<CourseDTO> UpdateCourseAsync(UpdateCourseDTO dto)
        {
            try
            {
                var existingCourse = await _dbContext.Courses.FirstOrDefaultAsync(e => e.CourseKey == dto.CourseKey);

                if (existingCourse == null)
                {
                    throw new UnauthorizedAccessException("Course trying to edit isn't found");
                }

                existingCourse.CourseName = dto.CourseName;
                existingCourse.CourseDescription = dto.CourseDescription;
                existingCourse.CoursePrice = dto.CoursePrice;

                await _dbContext.SaveChangesAsync();

                return existingCourse.ToDto();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error:", ex);
                throw;
            }
        }
    }
}
