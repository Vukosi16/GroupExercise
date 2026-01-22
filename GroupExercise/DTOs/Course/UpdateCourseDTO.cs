using System.ComponentModel.DataAnnotations;

namespace GroupExercise.DTOs.Course
{
    public record class UpdateCourseDTO(
        [Required] String CourseName,
        [Required] String CourseDescription,
        [Required] int CoursePrice
    );
}
