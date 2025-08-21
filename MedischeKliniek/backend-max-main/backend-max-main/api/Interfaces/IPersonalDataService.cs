using System.Threading.Tasks;
using Lionsgate_setup.src.model.User;
using Lionsgate_setup.src.model.MedicalProfessionals;
using api.Dtos;

namespace api.Interfaces
{
    public interface IPersonalDataService
    {
        Task<AppUser> GetUserByUserNameAsync(string userName);
        Task<MedicalProfessional> GetMedicalProfessionalByBSNAsync(int bsn);
        Task<PersonalDataDTO> GetPersonalDataAsync(string userName);
        Task<PersonalDataDTO> UpdatePersonalDataAsync(PersonalDataDTO personalDataDTO);
    }
}