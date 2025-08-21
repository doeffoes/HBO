using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ITM.Dtos;
using ITM.Helpers;

namespace ITM.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<PrescriptionDto>> GetPrescription(int BSN, QueryObject queryObject);
    }
}