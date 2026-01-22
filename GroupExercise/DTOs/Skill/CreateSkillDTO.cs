using System.Globalization;

namespace GroupExercise.DTOs.Skill
{
    public record class CreateSkillDTO(
        String SkillName,
        String CorrectedSkillName,
        int ProficiencyLevelId
    );

}
