namespace GroupExercise.DTOs.Course
{
    public record class UpdateCourseDTO(
        String CourseName,
        String CourseDescription,
        int CoursePrice
    );
}
