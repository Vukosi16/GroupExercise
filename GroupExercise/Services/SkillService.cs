using GroupExercise.DTOs.Skill;
using GroupExercise.Infrastructure;
using GroupExercise.Services.Interfaces;
using GroupExercise.Services.Mapping;
using Microsoft.EntityFrameworkCore;

namespace GroupExercise.Services
{
    public class SkillService : ISkillService
    {
        public readonly AppDbContext _dbContext;

        public async Task<IEnumerable<SkillDTO>> GetCreatedSkillsLastYearAsync()
        {
            try
            {
                var startOf2025 = new DateOnly(2025, 01, 01);
                var startOf2026 = new DateOnly(2026, 01, 01);

                var list = await _dbContext.Skills.Where(
                    s => s.CreatedDate >= startOf2025 &&
                         s.CreatedDate > startOf2026
                ).OrderBy(s => s.CorrectedSkillName).ToListAsync();

                return list.Select(l => l.ToDto());
            }catch (Exception ex)
            {
                Console.WriteLine("Error:", ex); //Would be an error log
                throw;
            }

        }

        public async Task<SkillDTO> CreateSkillAsync(CreateSkillDTO dto)
        {
            try
            {
                var skill = dto.ToEntity();
                skill.SkillKey = Guid.NewGuid();
                skill.CreatedDate = DateOnly.FromDateTime(DateTime.UtcNow);
                skill.IsApporved = false;
                skill.RecordStatusId = 1;

                await _dbContext.AddAsync(skill);
                await _dbContext.SaveChangesAsync();

                return skill.ToDto();
            }catch (Exception ex)
            {
                Console.WriteLine("Error:", ex); //would be an error log
                throw;
            }
        }
    }
}
