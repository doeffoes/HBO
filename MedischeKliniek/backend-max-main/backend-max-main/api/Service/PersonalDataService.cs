using api.Interfaces;
using api.Dtos;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace api.Service
{
    public class PersonalDataService
    {
        private readonly IPersonalDataService _repository;
        private readonly ILogger<PersonalDataService> _logger;

        public PersonalDataService(IPersonalDataService repository, ILogger<PersonalDataService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<PersonalDataDTO> GetPersonalDataAsync(string userName)
        {
            try
            {
                var user = await _repository.GetUserByUserNameAsync(userName);
                var medicalProfessional = await _repository.GetMedicalProfessionalByBSNAsync(user.BSN);

                if (medicalProfessional == null)
                {
                    _logger.LogWarning("No medical professional found for BSN '{BSN}' of user '{UserName}'.", user.BSN, userName);
                }

                var personalData = PersonalDataMapper.MapToPersonalDataDTO(user, medicalProfessional!);
                return personalData;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving personal data.", ex);
            }
        }
        public async Task<PersonalDataDTO> UpdatePersonalDataAsync(PersonalDataDTO personalDataDTO)
        {
            try
            {
                var updatedData = await _repository.UpdatePersonalDataAsync(personalDataDTO);
                return updatedData;
            }
            catch (KeyNotFoundException knfEx)
            {
                _logger.LogError(knfEx, "User with username '{UserName}' not found.", personalDataDTO.UserName);
                throw new KeyNotFoundException($"User with username '{personalDataDTO.UserName}' not found.", knfEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while updating personal data for user '{UserName}'.", personalDataDTO.UserName);
                throw new Exception("An unexpected error occurred while updating personal data.", ex);
            }
        }
    }
}