using GroupExercise.Domain.Entities;
using GroupExercise.DTOs.Skill;

namespace GroupExercise.Services.Interfaces
{
    public interface ISkillService
    {
        Task<IEnumerable<SkillDTO>> GetCreatedSkillsLastYearAsync();
        Task<SkillDTO> CreateSkillAsync(CreateSkillDTO dto);
    }
}
 