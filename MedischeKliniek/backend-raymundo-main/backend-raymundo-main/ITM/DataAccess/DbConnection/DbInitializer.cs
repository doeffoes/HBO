using DataAccess.Entities;
using DataAccess.Entities.User;
using DataAccess.Entities.Patient;
using DataAccess.Entities.MedicalProfessional;
using DataAccess.Entities.MedicalRecord;
using DataAccess.Entities.Passwords;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.DbConnection
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            // Ensure the database is created
            context.Database.EnsureCreated();

            // Remove existing data
            context.Passwords?.RemoveRange(context.Passwords);
            context.MedicalRecords?.RemoveRange(context.MedicalRecords);
            context.Patients?.RemoveRange(context.Patients);
            context.MedicalProfessionals?.RemoveRange(context.MedicalProfessionals);
            context.Users?.RemoveRange(context.Users);
            context.SaveChanges();

            // Check if the database is already seeded
            if (context.Users!.Any())
            {
                return;   // DB has been seeded
            }

            // Seed Users
            var users = new User[]
            {
                new User { BSN = 12345, UserName = "testuser", UserType = "Patient", FirstName = "Test", LastName = "User", ProfilePicture = "profile.jpg", PhoneNumber = 1234567890, StreetName = "Main St", AddressNumber = "123", City = "Amsterdam", PostalCode = "1234AB", CountryOfResidence = "Netherlands", InsurancePolicy = "Policy123", Province = "Noord-Holland" },
                new User { BSN = 67890, UserName = "doctor", UserType = "MedicalProfessional", FirstName = "John", LastName = "Doe", ProfilePicture = "profile.jpg", PhoneNumber = 987654321, StreetName = "Second St", AddressNumber = "456", City = "Rotterdam", PostalCode = "5678CD", CountryOfResidence = "Netherlands", InsurancePolicy = "Policy456", Province = "Zuid-Holland" }
            };
            context.Users?.AddRange(users);
            context.SaveChanges();

            // Seed Medical Professionals
            var medicalProfessionals = new MedicalProfessional[]
            {
                new MedicalProfessional { BSN = 67890, User = users[1], BIGNumber = 123456, YearsOfExperience = 10, DegreesAndCertifications = "MD", LicenseExpiryDate = DateTime.Now.AddYears(5), LanguagesSpoken = "Dutch, English", WorkSchedule = "Mon-Fri", ConsultationFee = 100.0m, AvailabilityStatus = "Available", ContactEmail = "doctor@example.com", OfficePhone = "123-456-7890", ClinicAddress = "Clinic St 1", ReviewRating = 4.5m, Specialties = "General Practitioner" }
            };
            context.MedicalProfessionals?.AddRange(medicalProfessionals);
            context.SaveChanges();

            // Seed Patients
            var patients = new Patient[]
            {
                new Patient { BSN = 12345, User = users[0], Allergies = "None", MedicalHistory = "Healthy", BloodType = "OPlus", Height = 180, Weight = 75.5m, CurrentMedications = "None", SmokingStatus = "Non-smoker", AlcoholConsumption = "Occasional", DrugConsumption = "None", ExerciseRoutine = "Regular", PrimaryPhysician = medicalProfessionals[0].BSN, Physician = medicalProfessionals[0] }
            };
            context.Patients?.AddRange(patients);
            context.SaveChanges();

            // Seed Medical Records
            var medicalRecords = new MedicalRecord[]
            {
                new MedicalRecord {PatientBSN = 12345, MedicalProfessionalBSN = 67890, DateOfRecord = DateTime.Now, Diagnosis = "Healthy", Treatment = "None", MedicationsPrescribed = "None", TestResults = "Normal", FollowUpRecommendations = "Regular check-up", Patient = patients[0], MedicalProfessional = medicalProfessionals[0] }
            };
            context.MedicalRecords?.AddRange(medicalRecords);
            context.SaveChanges();

            // Seed Passwords
            var passwords = new Passwords[]
            {
                new Passwords { BSN = 12345, PasswordHash = "hashedpassword1", Salt = "salt1", Current = 1, User = users[0] },
                new Passwords { BSN = 67890, PasswordHash = "hashedpassword2", Salt = "salt2", Current = 1, User = users[1] }
            };
            context.Passwords?.AddRange(passwords);
            context.SaveChanges();
        }
    }
}