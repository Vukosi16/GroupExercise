namespace GroupExercise.Domain.Entities
{
    public class ProfficiancyLevel
    {
        public int ProfficiancyLevelId { get; set; }
        public Guid ProfficiancyLevelKey { get; set; }
        public DateOnly CreatedDate { get; set; }
        public String Description { get; set; } = string.Empty;
        public DateTime RowVersion { get; set; }
        public int RecordStatusId { get; set; }
    }
}
