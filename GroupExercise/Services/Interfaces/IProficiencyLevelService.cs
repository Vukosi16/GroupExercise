using GroupExercise.Domain.Entities;

namespace GroupExercise.Services.Interfaces
{
    public class IProficiencyLevelService
    {
        Task<IEnumerable<ProficiencyLevel>> GetAllActiveAsync();
        Task<bool> DeleteAsync(Guid id);
    }
}
