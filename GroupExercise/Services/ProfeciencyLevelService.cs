using GroupExercise.Domain.Entities;
using GroupExercise.DTOs.ProficiencyLevel;
using GroupExercise.Infrastructure;
using GroupExercise.Services.Interfaces;
using GroupExercise.Services.Mapping;
using Microsoft.EntityFrameworkCore;

namespace GroupExercise.Services
{
    public class ProfeciencyLevelService : IProficiencyLevelService
    {
        public readonly AppDbContext _dbContext;

        public async Task<IEnumerable<ProficiencyLevelDTO>> GetAllActiveAsync()
        {
            try
            {
                var list = await _dbContext.ProficiencyLevels.Where(
                    p => p.RecordStatusId == 1
                ).ToListAsync();

                return list.Select(l => l.ToDto());
            }catch (Exception ex)
            {
                Console.WriteLine("Error", ex);
                throw;
            }

        }

        public async Task<bool> DeleteAsync(Guid key)
        {
            try
            {
                var deletedPLS = await _dbContext.ProficiencyLevels.FirstOrDefaultAsync(d => d.ProfficiancyLevelKey == key);

                if (deletedPLS == null)
                {
                    Console.WriteLine("PL not found"); //would be an erro log
                    return false;
                }

                deletedPLS.RecordStatusId = 2;
                await _dbContext.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error", ex);
                throw;
            }
        }
    }
}
