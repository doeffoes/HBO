using Lionsgate_setup.src.model.HealthData;
using ITM.Interfaces.Service;
using ITM.Interfaces.Repository;

namespace ITM.Service
{
    public class HealthDataService : IHealthDataService
    {
        private readonly IHealthDataRepository _healthDataRepository;

        public HealthDataService(IHealthDataRepository healthDataRepository)
        {
            _healthDataRepository = healthDataRepository;
        }

        public async Task<List<HealthData>> GetHealthDataAsync()
        {
            return await _healthDataRepository.GetHealthDataAsync();
        }
    }
}