namespace GroupExercise.DTOs.Skill
{
    public record class SkillDTO(
       int SkillId,
       Guid SkillKey,
       DateOnly CreatedDate,
       String SkillName,
       int ProficiencyLevelId,
       DateTime RowVersion,
       int RecordStatusId,
       bool IsApproved,
       String CorrectedSkillName
    );
}
