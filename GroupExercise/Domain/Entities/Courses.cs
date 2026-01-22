namespace GroupExercise.Domain.Entities
{
    public class Courses
    {
        public int CourseId { get; set; }
        public Guid CourseKey { get; set; }
        public DateOnly CreatedDate { get; set; }
        public String CourseName { get; set; } = string.Empty;
        public String CourseDescription { get; set; } = string.Empty;
        public String NQFLevel { get; set; } = string.Empty;
        public int DeliveryMethodId { get; set; }
        public String UnitstandardNo { get; set; } = string.Empty;
        public decimal Credits { get; set; }
        public int LearningsubfieldId { get; set; }
        public int MoodleCourseId { get; set; }
        public decimal CoursePrice { get; set; }
        public String CourseImage { get; set; } = string.Empty;
        public int CourseAverageRating { get; set; }
        public int RecommendedDuration { get; set; }
        public bool IsIndividualFree { get; set; }
        public bool IsIndividualPremiumFree { get; set; }
        public bool IsCorporateFree { get; set; }
        public bool IsCorporatePremiumFree { get; set; }
        public String Author { get; set; } = string.Empty;
        public bool IsDiscount { get; set; }
        public decimal Discount { get; set; }
        public bool IsFullCourse { get; set; }
        public bool IsAssessment { get; set; }
        public bool IsApproved { get; set; }
        public String CourseOverview { get; set; } = string.Empty;
        public int CourseAccessDuration { get; set; }
        public int CertificateId { get; set; }
        public DateTime RowVersion { get; set; }
        public int RecordStatusId { get; set; }
    }
}
