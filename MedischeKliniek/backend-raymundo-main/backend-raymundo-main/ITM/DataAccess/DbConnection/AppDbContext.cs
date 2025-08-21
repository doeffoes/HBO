
/// <summary>
/// Represents the application's database context.
/// </summary>
/// <param name="options">The options to be used by the DbContext.</param>
///
/// <remarks>
/// This class is responsible for configuring the database context and defining the DbSets for the various entities in the application.
/// </remarks>
using System.Reflection;
using Microsoft.EntityFrameworkCore;


namespace DataAccess.DbConnection;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    public DbSet<Entities.User.User>? Users { get; set; }
    public DbSet<Entities.MedicalProfessional.MedicalProfessional>? MedicalProfessionals { get; set; }
    public DbSet<Entities.Patient.Patient>? Patients { get; set; }
    public DbSet<Entities.Appointment.Appointment>? Appointments { get; set; }
    public DbSet<Entities.MedicalRecord.MedicalRecord>? MedicalRecords { get; set; }
    public DbSet<Entities.Medication.Medication>? Medications { get; set; }
    public DbSet<Entities.Prescription.Prescription>? Prescriptions { get; set; }
    public DbSet<Entities.Invoice.Invoice>? Invoices { get; set; }
    public DbSet<Entities.PatientNotification.PatientNotification>? PatientNotifications { get; set; }
    public DbSet<Entities.PatientMessage.PatientMessage>? PatientMessages { get; set; }
    public DbSet<Entities.Referral.Referral>? Referrals { get; set; }
    public DbSet<Entities.GpNote.GpNote>? GpNotes { get; set; }
    public DbSet<Entities.HealthData.HealthData>? HealthData { get; set; }
    public DbSet<Entities.HealthAnalyticsReport.HealthAnalyticsReport>? HealthAnalyticsReports { get; set; }
    public DbSet<Entities.DentalRecord.DentalRecord>? DentalRecords { get; set; }
    public DbSet<Entities.DentalProcedure.DentalProcedure>? DentalProcedures { get; set; }
    public DbSet<Entities.MedicalTest.MedicalTest>? MedicalTests { get; set; }
    public DbSet<Entities.Clinic.Clinic>? Clinics { get; set; }
    public DbSet<Entities.MedicalProfessionalClinic.MedicalProfessionalClinic>? MedicalProfessionalClinics { get; set; }
    public DbSet<Entities.Passwords.Passwords>? Passwords { get; set; }
    public DbSet<Entities.AppLogs.Logs>? Logs { get; set; }
    public DbSet<Entities.Session.Session>? Sessions { get; set; }
}
