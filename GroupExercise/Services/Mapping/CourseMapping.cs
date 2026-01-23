using GroupExercise.Domain.Entities;
using GroupExercise.DTOs.Course;

namespace GroupExercise.Services.Mapping
{
    public static class CourseMapping
    {
        public static CourseDTO ToDto(this Course course)
        {
            return new CourseDTO(
                course.CourseId,
                course.CourseKey,
                course.CreatedDate,
                course.CourseName,
                course.CourseDescription,
                course.NQFLevel,
                course.DeliveryMethodId,
                course.UnitstandardNo,
                course.Credits,
                course.LearningsubfieldId,
                course.MoodleCourseId,
                course.CoursePrice,
                course.CourseImage,
                course.CourseAverageRating,
                course.RecommendedDuration,
                course.IsIndividualFree,
                course.IsIndividualPremiumFree,
                course.IsCorporateFree,
                course.IsCorporatePremiumFree,
                course.Author,
                course.IsDiscount,
                course.Discount,
                course.IsFullCourse,
                course.IsAssessment,
                course.IsApproved,
                course.CourseOverview,
                course.CourseAccessDuration,
                course.CertificateId
            );
        }

        public static Course ToEntity(this UpdateCourseDTO dto)
        {
            return new Course()
            {
                CourseKey = dto.CourseKey,
                CourseName = dto.CourseName,
                CourseDescription = dto.CourseDescription,
                CoursePrice = dto.CoursePrice
            };
        }
    }
}
