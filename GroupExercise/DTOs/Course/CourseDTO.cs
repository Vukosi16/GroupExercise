namespace GroupExercise.DTOs.Course
{
    public record class CourseDTO(
        int CourseId,
        Guid CourseKey,
        DateOnly CreatedDate,
        string CourseName,
        string CourseDescription,
        string NQFLevel,
        int DeliveryMethodId,
        string UnitstandardNo,
        decimal Credits,
        int LearningsubfieldId,
        int MoodleCourseId,
        decimal CoursePrice,
        string CourseImage,
        int CourseAverageRating,
        int RecommendedDuration,
        bool IsIndividualFree,
        bool IsIndividualPremiumFree,
        bool IsCorporateFree,
        bool IsCorporatePremiumFree,
        string Author,
        bool IsDiscount,
        decimal Discount,
        bool IsFullCourse,
        bool IsAssessment,
        bool IsApproved,
        string CourseOverview,
        int CourseAccessDuration,
        int CertificateId
    );
}
