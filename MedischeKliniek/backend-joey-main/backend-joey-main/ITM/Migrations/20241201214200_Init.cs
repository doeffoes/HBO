using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITM.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "clinic",
                columns: table => new
                {
                    ClinicId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClinicName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ContactInformation = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SpecialtiesOffered = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clinic", x => x.ClinicId);
                });

            migrationBuilder.CreateTable(
                name: "medication",
                columns: table => new
                {
                    MedicationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ScientificName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Dosage = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Amount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medication", x => x.MedicationId);
                });

            migrationBuilder.CreateTable(
                name: "review",
                columns: table => new
                {
                    ReviewId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    PatientBSN = table.Column<int>(type: "int", nullable: false),
                    MedicalProfessionalBSN = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DateOfReview = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_review", x => x.ReviewId);
                });

            migrationBuilder.CreateTable(
                name: "user",
                columns: table => new
                {
                    BSN = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MiddleNames = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    UserType = table.Column<int>(type: "int", maxLength: 50, nullable: false),
                    ICEContactName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ICEContactPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ProfilePicture = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLogin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PhoneNumber = table.Column<int>(type: "int", maxLength: 20, nullable: false),
                    StreetName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    AddressNumber = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    City = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    Province = table.Column<int>(type: "int", nullable: false),
                    CountryOfResidence = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    InsurancePolicy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MaritalStatus = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user", x => x.BSN);
                    table.CheckConstraint("CK_User_Province", "Province IN (0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11)");
                    table.CheckConstraint("CK_User_UserType", "UserType IN (0, 1, 2, 3)");
                });

            migrationBuilder.CreateTable(
                name: "logs",
                columns: table => new
                {
                    LogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BSN = table.Column<int>(type: "int", nullable: false),
                    UserBSN = table.Column<int>(type: "int", nullable: false),
                    LogContent = table.Column<string>(type: "TEXT", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "DATETIME", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_logs", x => x.LogId);
                    table.ForeignKey(
                        name: "FK_logs_user_BSN",
                        column: x => x.BSN,
                        principalTable: "user",
                        principalColumn: "BSN");
                    table.ForeignKey(
                        name: "FK_logs_user_UserBSN",
                        column: x => x.UserBSN,
                        principalTable: "user",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "medical_professional",
                columns: table => new
                {
                    BSN = table.Column<int>(type: "int", nullable: false),
                    BIGNumber = table.Column<int>(type: "int", nullable: false),
                    YearsOfExperience = table.Column<int>(type: "int", nullable: false),
                    DegreesAndCertifications = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LicenseExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LanguagesSpoken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WorkSchedule = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConsultationFee = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    AvailabilityStatus = table.Column<int>(type: "int", nullable: false),
                    ContactEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OfficePhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClinicAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReviewRating = table.Column<decimal>(type: "decimal(3,2)", nullable: false),
                    Specialties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AffiliatedClinics = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medical_professional", x => x.BSN);
                    table.CheckConstraint("CK_MedicalProfessional_AvailabilityStatus", "AvailabilityStatus IN (0, 1, 2)");
                    table.ForeignKey(
                        name: "FK_medical_professional_user_BSN",
                        column: x => x.BSN,
                        principalTable: "user",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "passwords",
                columns: table => new
                {
                    BSN = table.Column<int>(type: "int", nullable: false),
                    PasswordId = table.Column<int>(type: "int", nullable: false),
                    UserBSN = table.Column<int>(type: "int", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Current = table.Column<int>(type: "int", nullable: false, defaultValue: 1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_passwords", x => x.BSN);
                    table.ForeignKey(
                        name: "FK_passwords_user_BSN",
                        column: x => x.BSN,
                        principalTable: "user",
                        principalColumn: "BSN");
                    table.ForeignKey(
                        name: "FK_passwords_user_UserBSN",
                        column: x => x.UserBSN,
                        principalTable: "user",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "session",
                columns: table => new
                {
                    SessionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BSN = table.Column<int>(type: "int", nullable: false),
                    SessionEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_session", x => x.SessionId);
                    table.ForeignKey(
                        name: "FK_session_user_BSN",
                        column: x => x.BSN,
                        principalTable: "user",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "medical_professional_clinic",
                columns: table => new
                {
                    MedicalProfessionalBSN = table.Column<int>(type: "int", nullable: false),
                    ClinicId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medical_professional_clinic", x => new { x.MedicalProfessionalBSN, x.ClinicId });
                    table.ForeignKey(
                        name: "FK_medical_professional_clinic_clinic_ClinicId",
                        column: x => x.ClinicId,
                        principalTable: "clinic",
                        principalColumn: "ClinicId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_medical_professional_clinic_medical_professional_MedicalProfessionalBSN",
                        column: x => x.MedicalProfessionalBSN,
                        principalTable: "medical_professional",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "patient",
                columns: table => new
                {
                    BSN = table.Column<int>(type: "int", nullable: false),
                    Allergies = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MedicalHistory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BloodType = table.Column<int>(type: "int", maxLength: 5, nullable: true),
                    Height = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    CurrentMedications = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SmokingStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AlcoholConsumption = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DrugConsumption = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExerciseRoutine = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrimaryPhysician = table.Column<int>(type: "int", nullable: false),
                    DateOfRegistration = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FamilyHistory = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient", x => x.BSN);
                    table.CheckConstraint("CK_Patient_BloodType", "BloodType IN (0, 1, 2, 3, 4, 5, 6, 7)");
                    table.ForeignKey(
                        name: "FK_patient_medical_professional_PrimaryPhysician",
                        column: x => x.PrimaryPhysician,
                        principalTable: "medical_professional",
                        principalColumn: "BSN");
                    table.ForeignKey(
                        name: "FK_patient_user_BSN",
                        column: x => x.BSN,
                        principalTable: "user",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "appointment",
                columns: table => new
                {
                    AppointmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientBSN = table.Column<int>(type: "int", nullable: false),
                    MedicalProfessionalBSN = table.Column<int>(type: "int", nullable: false),
                    AppointmentDateAndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClinicLocation = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ReasonForVisit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NotesOrObservations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_appointment", x => x.AppointmentId);
                    table.CheckConstraint("CK_Appointment_Status", "Status IN ('Scheduled', 'Completed', 'Canceled')");
                    table.ForeignKey(
                        name: "FK_appointment_medical_professional_MedicalProfessionalBSN",
                        column: x => x.MedicalProfessionalBSN,
                        principalTable: "medical_professional",
                        principalColumn: "BSN");
                    table.ForeignKey(
                        name: "FK_appointment_patient_PatientBSN",
                        column: x => x.PatientBSN,
                        principalTable: "patient",
                        principalColumn: "BSN");
                });

            migrationBuilder.CreateTable(
                name: "dental_procedure",
                columns: table => new
                {
                    ProcedureId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientBSN = table.Column<int>(type: "int", nullable: false),
                    MedicalProfessionalBSN = table.Column<int>(type: "int", nullable: false),
                    ProcedureName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DateOfProcedure = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Cost = table.Column<decimal>(type: "decimal(9,2)", nullable: false),
                    MaterialsUsed = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    AnesthesiaUsed = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dental_procedure", x => x.ProcedureId);
                    table.ForeignKey(
                        name: "FK_dental_procedure_medical_professional_MedicalProfessionalBSN",
                        column: x => x.MedicalProfessionalBSN,
                        principalTable: "medical_professional",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_dental_procedure_patient_PatientBSN",
                        column: x => x.PatientBSN,
                        principalTable: "patient",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "dental_record",
                columns: table => new
                {
                    RecordId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientBSN = table.Column<int>(type: "int", nullable: false),
                    MedicalProfessionalBSN = table.Column<int>(type: "int", nullable: false),
                    DateOfRecord = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DentalDiagnosis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TreatmentProvided = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeethCleaned = table.Column<int>(type: "int", nullable: false),
                    XRayResults = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NextDentalAppointment = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dental_record", x => x.RecordId);
                    table.ForeignKey(
                        name: "FK_dental_record_medical_professional_MedicalProfessionalBSN",
                        column: x => x.MedicalProfessionalBSN,
                        principalTable: "medical_professional",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_dental_record_patient_PatientBSN",
                        column: x => x.PatientBSN,
                        principalTable: "patient",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gp_note",
                columns: table => new
                {
                    NoteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientBSN = table.Column<int>(type: "int", nullable: false),
                    GeneralPractitionerBSN = table.Column<int>(type: "int", nullable: false),
                    DateOfNote = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ObservationOrComment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NextStepOrPlan = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gp_note", x => x.NoteId);
                    table.ForeignKey(
                        name: "FK_gp_note_medical_professional_GeneralPractitionerBSN",
                        column: x => x.GeneralPractitionerBSN,
                        principalTable: "medical_professional",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_gp_note_patient_PatientBSN",
                        column: x => x.PatientBSN,
                        principalTable: "patient",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "health_analytics_report",
                columns: table => new
                {
                    ReportId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientBSN = table.Column<int>(type: "int", nullable: false),
                    GeneratedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AnalysisSummary = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    HealthRiskPrediction = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Recommendations = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_health_analytics_report", x => x.ReportId);
                    table.ForeignKey(
                        name: "FK_health_analytics_report_patient_PatientBSN",
                        column: x => x.PatientBSN,
                        principalTable: "patient",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "health_data",
                columns: table => new
                {
                    DataId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientBSN = table.Column<int>(type: "int", nullable: false),
                    DateOfCollection = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HeartRate = table.Column<int>(type: "int", nullable: true),
                    BloodPressure = table.Column<int>(type: "int", nullable: true),
                    CholesterolLevels = table.Column<int>(type: "int", nullable: true),
                    BloodSugarLevels = table.Column<int>(type: "int", nullable: true),
                    BMI = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    SleepPatterns = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StepCount = table.Column<int>(type: "int", nullable: true),
                    CaloricIntake = table.Column<int>(type: "int", nullable: true),
                    ExerciseDuration = table.Column<int>(type: "int", nullable: true),
                    MentalHealthAssessment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DietaryHabits = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubstanceHistory = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_health_data", x => x.DataId);
                    table.ForeignKey(
                        name: "FK_health_data_patient_PatientBSN",
                        column: x => x.PatientBSN,
                        principalTable: "patient",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "invoice",
                columns: table => new
                {
                    InvoiceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientBSN = table.Column<int>(type: "int", nullable: false),
                    DateIssued = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ServicesRendered = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(9,2)", nullable: false),
                    PaymentStatus = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    PaymentMethod = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invoice", x => x.InvoiceId);
                    table.ForeignKey(
                        name: "FK_invoice_patient_PatientBSN",
                        column: x => x.PatientBSN,
                        principalTable: "patient",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "medical_record",
                columns: table => new
                {
                    RecordId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientBSN = table.Column<int>(type: "int", nullable: false),
                    MedicalProfessionalBSN = table.Column<int>(type: "int", nullable: false),
                    DateOfRecord = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Diagnosis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Treatment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MedicationsPrescribed = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TestResults = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FollowUpRecommendations = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medical_record", x => x.RecordId);
                    table.ForeignKey(
                        name: "FK_medical_record_medical_professional_MedicalProfessionalBSN",
                        column: x => x.MedicalProfessionalBSN,
                        principalTable: "medical_professional",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_medical_record_patient_PatientBSN",
                        column: x => x.PatientBSN,
                        principalTable: "patient",
                        principalColumn: "BSN");
                });

            migrationBuilder.CreateTable(
                name: "medical_test",
                columns: table => new
                {
                    TestId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientBSN = table.Column<int>(type: "int", nullable: false),
                    MedicalProfessionalBSN = table.Column<int>(type: "int", nullable: false),
                    TestName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DateOfTest = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Results = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfResults = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LabInformation = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medical_test", x => x.TestId);
                    table.ForeignKey(
                        name: "FK_medical_test_medical_professional_MedicalProfessionalBSN",
                        column: x => x.MedicalProfessionalBSN,
                        principalTable: "medical_professional",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_medical_test_patient_PatientBSN",
                        column: x => x.PatientBSN,
                        principalTable: "patient",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "patient_message",
                columns: table => new
                {
                    MessageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientBSN = table.Column<int>(type: "int", nullable: false),
                    MedicalProfessionalBSN = table.Column<int>(type: "int", nullable: false),
                    DateSend = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MessageContent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReplyStatus = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_message", x => x.MessageId);
                    table.ForeignKey(
                        name: "FK_patient_message_medical_professional_MedicalProfessionalBSN",
                        column: x => x.MedicalProfessionalBSN,
                        principalTable: "medical_professional",
                        principalColumn: "BSN");
                    table.ForeignKey(
                        name: "FK_patient_message_patient_PatientBSN",
                        column: x => x.PatientBSN,
                        principalTable: "patient",
                        principalColumn: "BSN");
                });

            migrationBuilder.CreateTable(
                name: "patient_notification",
                columns: table => new
                {
                    NotificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientBSN = table.Column<int>(type: "int", nullable: false),
                    DateOfNotification = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_notification", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_patient_notification_patient_PatientBSN",
                        column: x => x.PatientBSN,
                        principalTable: "patient",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "prescription",
                columns: table => new
                {
                    PrescriptionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientBSN = table.Column<int>(type: "int", nullable: false),
                    MedicalProfessionalBSN = table.Column<int>(type: "int", nullable: false),
                    MedicationId = table.Column<int>(type: "int", nullable: false),
                    Frequency = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Duration = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DateOfIssue = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PharmacyInformation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartTraject = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTraject = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prescription", x => x.PrescriptionId);
                    table.ForeignKey(
                        name: "FK_prescription_medical_professional_MedicalProfessionalBSN",
                        column: x => x.MedicalProfessionalBSN,
                        principalTable: "medical_professional",
                        principalColumn: "BSN");
                    table.ForeignKey(
                        name: "FK_prescription_medication_MedicationId",
                        column: x => x.MedicationId,
                        principalTable: "medication",
                        principalColumn: "MedicationId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_prescription_patient_PatientBSN",
                        column: x => x.PatientBSN,
                        principalTable: "patient",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "referral",
                columns: table => new
                {
                    ReferralId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientBSN = table.Column<int>(type: "int", nullable: false),
                    MedicalProfessionalBSN = table.Column<int>(type: "int", nullable: false),
                    ReferredTo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ReasonForReferral = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfReferral = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReferralStatus = table.Column<int>(type: "int", nullable: false),
                    BSN = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_referral", x => x.ReferralId);
                    table.ForeignKey(
                        name: "FK_referral_medical_professional_MedicalProfessionalBSN",
                        column: x => x.MedicalProfessionalBSN,
                        principalTable: "medical_professional",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_referral_patient_PatientBSN",
                        column: x => x.PatientBSN,
                        principalTable: "patient",
                        principalColumn: "BSN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_appointment_MedicalProfessionalBSN",
                table: "appointment",
                column: "MedicalProfessionalBSN");

            migrationBuilder.CreateIndex(
                name: "IX_appointment_PatientBSN",
                table: "appointment",
                column: "PatientBSN");

            migrationBuilder.CreateIndex(
                name: "IX_dental_procedure_MedicalProfessionalBSN",
                table: "dental_procedure",
                column: "MedicalProfessionalBSN");

            migrationBuilder.CreateIndex(
                name: "IX_dental_procedure_PatientBSN",
                table: "dental_procedure",
                column: "PatientBSN");

            migrationBuilder.CreateIndex(
                name: "IX_dental_record_MedicalProfessionalBSN",
                table: "dental_record",
                column: "MedicalProfessionalBSN");

            migrationBuilder.CreateIndex(
                name: "IX_dental_record_PatientBSN",
                table: "dental_record",
                column: "PatientBSN");

            migrationBuilder.CreateIndex(
                name: "IX_gp_note_GeneralPractitionerBSN",
                table: "gp_note",
                column: "GeneralPractitionerBSN");

            migrationBuilder.CreateIndex(
                name: "IX_gp_note_PatientBSN",
                table: "gp_note",
                column: "PatientBSN");

            migrationBuilder.CreateIndex(
                name: "IX_health_analytics_report_PatientBSN",
                table: "health_analytics_report",
                column: "PatientBSN");

            migrationBuilder.CreateIndex(
                name: "IX_health_data_PatientBSN",
                table: "health_data",
                column: "PatientBSN");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_PatientBSN",
                table: "invoice",
                column: "PatientBSN");

            migrationBuilder.CreateIndex(
                name: "IX_logs_BSN",
                table: "logs",
                column: "BSN");

            migrationBuilder.CreateIndex(
                name: "IX_logs_UserBSN",
                table: "logs",
                column: "UserBSN");

            migrationBuilder.CreateIndex(
                name: "IX_medical_professional_clinic_ClinicId",
                table: "medical_professional_clinic",
                column: "ClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_medical_record_MedicalProfessionalBSN",
                table: "medical_record",
                column: "MedicalProfessionalBSN");

            migrationBuilder.CreateIndex(
                name: "IX_medical_record_PatientBSN",
                table: "medical_record",
                column: "PatientBSN");

            migrationBuilder.CreateIndex(
                name: "IX_medical_test_MedicalProfessionalBSN",
                table: "medical_test",
                column: "MedicalProfessionalBSN");

            migrationBuilder.CreateIndex(
                name: "IX_medical_test_PatientBSN",
                table: "medical_test",
                column: "PatientBSN");

            migrationBuilder.CreateIndex(
                name: "IX_passwords_UserBSN",
                table: "passwords",
                column: "UserBSN");

            migrationBuilder.CreateIndex(
                name: "IX_patient_PrimaryPhysician",
                table: "patient",
                column: "PrimaryPhysician");

            migrationBuilder.CreateIndex(
                name: "IX_patient_message_MedicalProfessionalBSN",
                table: "patient_message",
                column: "MedicalProfessionalBSN");

            migrationBuilder.CreateIndex(
                name: "IX_patient_message_PatientBSN",
                table: "patient_message",
                column: "PatientBSN");

            migrationBuilder.CreateIndex(
                name: "IX_patient_notification_PatientBSN",
                table: "patient_notification",
                column: "PatientBSN");

            migrationBuilder.CreateIndex(
                name: "IX_prescription_MedicalProfessionalBSN",
                table: "prescription",
                column: "MedicalProfessionalBSN");

            migrationBuilder.CreateIndex(
                name: "IX_prescription_MedicationId",
                table: "prescription",
                column: "MedicationId");

            migrationBuilder.CreateIndex(
                name: "IX_prescription_PatientBSN",
                table: "prescription",
                column: "PatientBSN");

            migrationBuilder.CreateIndex(
                name: "IX_referral_MedicalProfessionalBSN",
                table: "referral",
                column: "MedicalProfessionalBSN");

            migrationBuilder.CreateIndex(
                name: "IX_referral_PatientBSN",
                table: "referral",
                column: "PatientBSN");

            migrationBuilder.CreateIndex(
                name: "IX_session_BSN",
                table: "session",
                column: "BSN");

            migrationBuilder.CreateIndex(
                name: "IX_user_UserName",
                table: "user",
                column: "UserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "appointment");

            migrationBuilder.DropTable(
                name: "dental_procedure");

            migrationBuilder.DropTable(
                name: "dental_record");

            migrationBuilder.DropTable(
                name: "gp_note");

            migrationBuilder.DropTable(
                name: "health_analytics_report");

            migrationBuilder.DropTable(
                name: "health_data");

            migrationBuilder.DropTable(
                name: "invoice");

            migrationBuilder.DropTable(
                name: "logs");

            migrationBuilder.DropTable(
                name: "medical_professional_clinic");

            migrationBuilder.DropTable(
                name: "medical_record");

            migrationBuilder.DropTable(
                name: "medical_test");

            migrationBuilder.DropTable(
                name: "passwords");

            migrationBuilder.DropTable(
                name: "patient_message");

            migrationBuilder.DropTable(
                name: "patient_notification");

            migrationBuilder.DropTable(
                name: "prescription");

            migrationBuilder.DropTable(
                name: "referral");

            migrationBuilder.DropTable(
                name: "review");

            migrationBuilder.DropTable(
                name: "session");

            migrationBuilder.DropTable(
                name: "clinic");

            migrationBuilder.DropTable(
                name: "medication");

            migrationBuilder.DropTable(
                name: "patient");

            migrationBuilder.DropTable(
                name: "medical_professional");

            migrationBuilder.DropTable(
                name: "user");
        }
    }
}
