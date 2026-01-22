using GroupExercise.Domain.Entities;
using GroupExercise.DTOs.ProficiencyLevel;

namespace GroupExercise.Services.Mapping
{
    public static class ProficiencyLevelMapping
    {
        public static ProficiencyLevelDTO ToDto(this ProficiencyLevel proficiency)
        {
            return new ProficiencyLevelDTO(
                proficiency.ProfficiancyLevelId,
                proficiency.ProfficiancyLevelKey,
                proficiency.CreatedDate,
                proficiency.Description,
                proficiency.RowVersion,
                proficiency.RecordStatusId
            );
        }
    }
}
