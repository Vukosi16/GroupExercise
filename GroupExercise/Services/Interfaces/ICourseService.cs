using GroupExercise.Domain.Entities;
using GroupExercise.DTOs.Course;

namespace GroupExercise.Services.Interfaces
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseDTO>> GetListApprovedCourseAsync();
        Task<CourseDTO> UpdateCourseAsync(UpdateCourseDTO dto);
    }
}
