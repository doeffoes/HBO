using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Lionsgate_setup.src.model.HealthData;

namespace ITM.Interfaces.Repository
{
    public interface IHealthDataRepository
    {
        Task<List<HealthData>> GetHealthDataAsync();
    }
}