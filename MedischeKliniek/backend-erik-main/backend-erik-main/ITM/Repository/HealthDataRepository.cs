using System.Collections.Generic;
using System.Threading.Tasks;
using api.Data;
using ITM.Interfaces.Repository;
using Lionsgate_setup.src.model.HealthData;
using Microsoft.EntityFrameworkCore;

namespace ITM.Repository
{
    public class HealthDataRepository : IHealthDataRepository
    {
        private readonly ApplicationDBContext _context;

        public HealthDataRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<HealthData>> GetHealthDataAsync()
        {
            return await _context.HealthData.ToListAsync();
        }
    }
}