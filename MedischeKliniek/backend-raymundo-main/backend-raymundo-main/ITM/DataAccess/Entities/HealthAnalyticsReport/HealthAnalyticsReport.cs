using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Entities.HealthAnalyticsReport;

public class HealthAnalyticsReport
{
        [Key]
        public int ReportId { get; set; }

        [Required]
        public int PatientBSN { get; set; }

        [ForeignKey("PatientBSN")]
        public required Patient.Patient Patient { get; set; }  // Navigatie naar Patient

        [Required]
        public DateTime GeneratedDate { get; set; }

        [Required]
        [MaxLength(255)]
        public required string AnalysisSummary { get; set; }

        public string? HealthRiskPrediction { get; set; }

        public string? Recommendations { get; set; }
}
