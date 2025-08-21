using ITM.Helpers;
using ITM.Models.Models;
using Lionsgate_setup.src.model.Prescription;

namespace ITM.Interfaces
{
    public interface IPatientRepository
    {
        Task<PaginatedList<Prescription?>> FindByIdAsync(int BSN, QueryObject queryObject);
    }
}