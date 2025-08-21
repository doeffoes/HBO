using System.Reflection;
using Lionsgate_setup.src.model;
using Lionsgate_setup.src.model.Appointment;
using Lionsgate_setup.src.model.Clinic;
using Lionsgate_setup.src.model.DentalRecord;
using Lionsgate_setup.src.model.GpNote;
using Lionsgate_setup.src.model.HealthData;
using Lionsgate_setup.src.model.Invoice;
using Lionsgate_setup.src.model.Logs;
using Lionsgate_setup.src.model.MedicalProfessionalClinic;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Lionsgate_setup.src.model.MedicalTest;
using Lionsgate_setup.src.model.Passwords;
using Lionsgate_setup.src.model.PatientMessage;
using Lionsgate_setup.src.model.PatientNotification;
using Lionsgate_setup.src.model.Patients;
using Lionsgate_setup.src.model.Prescription;
using Lionsgate_setup.src.model.Referral;
using Lionsgate_setup.src.model.User;
using Lionsgate_setup.src.Models.Appointment;
using Lionsgate_setup.src.Models.Clinic;
using Lionsgate_setup.src.Models.DentalProcedure;
using Lionsgate_setup.src.Models.DentalRecord;
using Lionsgate_setup.src.Models.GpNote;
using Lionsgate_setup.src.Models.HealthAnalyticsReport;
using Lionsgate_setup.src.Models.HealthData;
using Lionsgate_setup.src.Models.Invoice;
using Lionsgate_setup.src.Models.Logs;
using Lionsgate_setup.src.Models.MedicalProfessionalClinic;
using Lionsgate_setup.src.Models.medicalProfessionals;
using Lionsgate_setup.src.Models.MedicalTest;
using Lionsgate_setup.src.Models.Medication;
using Lionsgate_setup.src.Models.Passwords;
using Lionsgate_setup.src.Models.PatientMessage;
using Lionsgate_setup.src.Models.PatientNotification;
using Lionsgate_setup.src.Models.Patients;
using Lionsgate_setup.src.Models.Prescription;
using Lionsgate_setup.src.Models.Referral;
using Lionsgate_setup.src.Models.User;
using Microsoft.EntityFrameworkCore;
using Lionsgate_setup.src.model.Session;
using Lionsgate_setup.src.Models.Session;

namespace api.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
        : base(options)
        {
            Users = Set<AppUser>();
            MedicalProfessionals = Set<MedicalProfessional>();
            Patients = Set<Patient>();
            Appointments = Set<Appointment>();
            MedicalRecords = Set<MedicalRecord>();
            Medications = Set<Medication>();
            Prescriptions = Set<Prescription>();
            Invoices = Set<Invoice>();
            PatientNotifications = Set<PatientNotification>();
            PatientMessages = Set<PatientMessage>();
            Referrals = Set<Referral>();
            GpNotes = Set<GpNote>();
            HealthData = Set<HealthData>();
            HealthAnalyticsReports = Set<HealthAnalyticsReport>();
            DentalRecords = Set<DentalRecord>();
            DentalProcedures = Set<DentalProcedure>();
            MedicalTests = Set<MedicalTest>();
            Clinics = Set<Clinic>();
            MedicalProfessionalClinics = Set<MedicalProfessionalClinic>();
            Passwords = Set<Passwords>();
            Logs = Set<Logs>();
            Sessions = Set<Session>();
        }

        public DbSet<AppUser> Users { get; set; }
        public DbSet<MedicalProfessional> MedicalProfessionals { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }
        public DbSet<Medication> Medications { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<PatientNotification> PatientNotifications { get; set; }
        public DbSet<PatientMessage> PatientMessages { get; set; }
        public DbSet<Referral> Referrals { get; set; }
        public DbSet<GpNote> GpNotes { get; set; }
        public DbSet<HealthData> HealthData { get; set; }
        public DbSet<HealthAnalyticsReport> HealthAnalyticsReports { get; set; }
        public DbSet<DentalRecord> DentalRecords { get; set; }
        public DbSet<DentalProcedure> DentalProcedures { get; set; }
        public DbSet<MedicalTest> MedicalTests { get; set; }
        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<MedicalProfessionalClinic> MedicalProfessionalClinics { get; set; }
        public DbSet<Passwords> Passwords { get; set; }
        public DbSet<Logs> Logs { get; set; }
        public DbSet<Session> Sessions { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.ApplyConfiguration(new PatientConfiguration());
            modelBuilder.ApplyConfiguration(new MedicalProfessionalConfiguration());
            modelBuilder.ApplyConfiguration(new PrescriptionConfiguration());
            modelBuilder.ApplyConfiguration(new MedicationConfiguration());
            modelBuilder.ApplyConfiguration(new AppUserConfiguration());
            modelBuilder.ApplyConfiguration(new AppointmentConfiguration());
            modelBuilder.ApplyConfiguration(new ClinicConfiguration());
            modelBuilder.ApplyConfiguration(new DentalProcedureConfiguration());
            modelBuilder.ApplyConfiguration(new DentalRecordConfiguration());
            modelBuilder.ApplyConfiguration(new GpNoteConfiguration());
            modelBuilder.ApplyConfiguration(new HealthDataConfiguration());
            modelBuilder.ApplyConfiguration(new HealthAnalyticsReportConfiguration());
            modelBuilder.ApplyConfiguration(new InvoiceConfiguration());
            modelBuilder.ApplyConfiguration(new LogsConfiguration());
            modelBuilder.ApplyConfiguration(new MedicalProfessionalClinicConfiguration());
            modelBuilder.ApplyConfiguration(new MedicalRecordConfiguration());
            modelBuilder.ApplyConfiguration(new MedicalTestConfiguration());
            modelBuilder.ApplyConfiguration(new PasswordsConfiguration());
            modelBuilder.ApplyConfiguration(new PatientMessageConfiguration());
            modelBuilder.ApplyConfiguration(new PatientNotificationConfiguration());
            modelBuilder.ApplyConfiguration(new ReferralConfiguration());
            modelBuilder.ApplyConfiguration(new SessionConfiguration());
        }
    }
}