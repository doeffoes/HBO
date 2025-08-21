using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lionsgate_setup.src.model.Patients;

namespace Lionsgate_setup.src.model.HealthData;

public class HealthData
{
    [Key]
        public int DataId { get; set; }

        [Required]
        public required int PatientBSN { get; set; }

        [ForeignKey("PatientBSN")]
        public required Patient Patient { get; set; }  // Navigatie naar Patient

        [Required]
        public DateTime DateOfCollection { get; set; }

        public int? HeartRate { get; set; }

        public int? BloodPressure { get; set; }

        public int? CholesterolLevels { get; set; }

        public int? BloodSugarLevels { get; set; }

        public decimal? BMI { get; set; }

        public string? SleepPatterns { get; set; }

        public int? StepCount { get; set; }

        public int? CaloricIntake { get; set; }

        public int? ExerciseDuration { get; set; }

        public string? MentalHealthAssessment { get; set; }

        public string? DietaryHabits { get; set; }

        public string? SubstanceHistory { get; set; }
}
