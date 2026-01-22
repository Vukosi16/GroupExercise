using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace GroupExercise.DTOs.Skill
{
    public record class CreateSkillDTO(
        [Required] String SkillName,
        String CorrectedSkillName,
        int ProficiencyLevelId
    );

}
