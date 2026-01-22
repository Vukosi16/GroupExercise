using GroupExercise.Domain.Entities;

namespace GroupExercise.Services.Interfaces
{
    public interface IProficiencyLevelService
    {
        Task<IEnumerable<ProficiencyLevel>> GetAllActiveAsync();
        Task<bool> DeleteAsync(Guid id);
    }
}
