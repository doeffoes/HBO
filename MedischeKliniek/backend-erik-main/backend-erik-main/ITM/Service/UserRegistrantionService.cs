using api.Dtos.Account;
using ITM.Interfaces;
using Lionsgate_setup.src.model.User;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using api.Interfaces;
using ITM.Dtos;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace ITM.Service
{
    public class UserRegistrationService : IUserRegistrationService
    {
        private readonly IUserRepository _userRepository;

        public UserRegistrationService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<(bool isValid, IEnumerable<string> errors)> ValidateRegistration(RegisterDto registerDto)
        {
            var errors = new List<string>();

            var validationErrors = ValidateRegisterDto(registerDto).Where(e => e != null).Cast<string>().ToList();
            errors.AddRange(validationErrors);

            if (errors.Any())
            {
                errors.AddRange(validationErrors.Select(r => r));
            }

            // Check if username already exists
            var userExists = await _userRepository.UserExists(registerDto.UserName ?? string.Empty);
            if (userExists)
            {
                errors.Add("User already exists");
            }

            return (isValid: !errors.Any(), errors: errors);
        }

        public async Task<AppUser?> RegisterUser(AppUser appUser, string password)
        {
            return await _userRepository.RegisterUser(appUser, password);
        }

        private IEnumerable<string?> ValidateRegisterDto(RegisterDto registerDto)
        {
            var validationContext = new ValidationContext(registerDto);
            var validationResults = new List<ValidationResult>();

            if (!Validator.TryValidateObject(registerDto, validationContext, validationResults, true))
            {
                foreach (var validationResult in validationResults)
                {
                    yield return validationResult.ErrorMessage;
                }
            }
        }
    }
}