using GroupExercise.Domain.Entities;
using GroupExercise.DTOs.ProficiencyLevel;

namespace GroupExercise.Services.Interfaces
{
    public interface IProficiencyLevelService
    {
        Task<IEnumerable<ProficiencyLevelDTO>> GetAllActiveAsync();
        Task<bool> DeleteAsync(Guid key);
    }
}
