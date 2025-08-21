using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Lionsgate_setup.src.model.HealthData;

namespace ITM.Interfaces.Service
{
    public interface IHealthDataService
    {
        Task<List<HealthData>> GetHealthDataAsync();
    }
}