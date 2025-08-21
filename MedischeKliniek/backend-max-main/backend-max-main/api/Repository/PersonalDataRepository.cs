using api.Data;
using Lionsgate_setup.src.model.User;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Microsoft.EntityFrameworkCore;
using api.Dtos;
using api.Interfaces;
using System;
using System.Threading.Tasks;

namespace api.Repository
{
    public class PersonalDataRepository : IPersonalDataService
    {
        private readonly ApplicationDBContext _context;

        public PersonalDataRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<AppUser> GetUserByUserNameAsync(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                throw new ArgumentException("Username cannot be null or empty.");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with username '{userName}' was not found.");
            }
            return user;
        }

        public async Task<MedicalProfessional> GetMedicalProfessionalByBSNAsync(int bsn)
        {
            if (bsn <= 0 || bsn.ToString().Length != 9)
            {
                throw new ArgumentException("BSN must be a positive integer and exactly 9 digits long.");
            }

            var medicalProfessional = await _context.MedicalProfessionals.FirstOrDefaultAsync(mp => mp.BSN == bsn);
            return medicalProfessional!;
        }

        public async Task<PersonalDataDTO> GetPersonalDataAsync(string userName)
        {
            var user = await GetUserByUserNameAsync(userName);
            var medicalProfessional = await GetMedicalProfessionalByBSNAsync(user.BSN);
            return PersonalDataMapper.MapToPersonalDataDTO(user, medicalProfessional);
        }

        public async Task<PersonalDataDTO> UpdatePersonalDataAsync(PersonalDataDTO personalDataDTO)
        {
            var user = await GetUserByUserNameAsync(personalDataDTO.UserName) ?? throw new KeyNotFoundException($"User with username '{personalDataDTO.UserName}' not found.");

            // Update user fields, except BSN
            user.FirstName = personalDataDTO.PersonalName.Split(' ')[0];
            user.LastName = personalDataDTO.PersonalName.Split(' ').Last();
            user.ICEContactName = personalDataDTO.EmergencyContactName;
            user.ICEContactPhone = personalDataDTO.EmergencyContactPhone;
            user.PhoneNumber = int.Parse(personalDataDTO.PhoneNumber);
            user.StreetName = personalDataDTO.Address.Split(',')[0];
            user.City = personalDataDTO.Address.Split(',')[2];
            user.PostalCode = personalDataDTO.Address.Split(',')[4];
            user.LastLogin = DateTime.Parse(personalDataDTO.DateUpdated.ToString());

            _context.Users.Update(user); // Update the user without changing the BSN
            await _context.SaveChangesAsync();

            // Update medical professional if exists
            var medicalProfessional = await GetMedicalProfessionalByBSNAsync(user.BSN);
            if (medicalProfessional != null)
            {
                medicalProfessional.ContactEmail = personalDataDTO.PrimaryDoctorEmail;
                medicalProfessional.OfficePhone = personalDataDTO.PrimaryDoctorPhone;

                _context.MedicalProfessionals.Update(medicalProfessional);
                await _context.SaveChangesAsync();
            }

            return PersonalDataMapper.MapToPersonalDataDTO(user, medicalProfessional!);
        }
    }
}
