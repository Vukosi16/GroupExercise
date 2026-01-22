using GroupExercise.Domain.Entities;
using GroupExercise.DTOs.Skill;

namespace GroupExercise.Services.Mapping
{
    public static class SkillMapping
    {
        public static SkillDTO ToDto(this Skill skill)
        {
            return new SkillDTO(
                skill.SkillId,
                skill.SkillKey,
                skill.CreatedDate,
                skill.SkillName,
                skill.ProfficiancyLevelID,
                skill.RowVersion,
                skill.RecordStatusId,
                skill.IsApporved,
                skill.CorrectedSkillName
            );
        }

        public static Skill ToEntity(this CreateSkillDTO dto)
        {
            return new Skill()
            {
                SkillName = dto.SkillName,
                CorrectedSkillName = dto.CorrectedSkillName,
                ProfficiancyLevelID = dto.ProficiencyLevelId
            };
        }
    }
}
