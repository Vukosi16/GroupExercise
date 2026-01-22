namespace GroupExercise.Domain.Entities
{
    public class Skill
    {
        public int SkillId { get; set; }
        public Guid SkillKey { get; set; }
        public DateOnly CreatedDate { get; set; }
        public String SkillName { get; set; } = string.Empty;
        public int ProfficiancyLevelID { get; set; }
        public DateTime RowVersion { get; set; }
        public int RecordStatusId { get; set; }
        public bool IsApporved { get; set; }
        public String CorrectedSkillName { get; set; } = string.Empty;

    }
}
