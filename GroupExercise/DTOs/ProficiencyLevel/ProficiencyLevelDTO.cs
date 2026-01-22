using Microsoft.AspNetCore.Http.HttpResults;

namespace GroupExercise.DTOs.ProficiencyLevel
{
    public record class ProficiencyLevelDTO(
        int ProficiencyLevelId,
        Guid ProficiencyLevelKey,
        DateOnly CreatedDate,
        String Description,
        DateTime RowVersion,
        int RecordStatusId
    );
}
