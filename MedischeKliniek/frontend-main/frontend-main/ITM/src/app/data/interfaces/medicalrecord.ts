export interface MedicalRecord {
    patientBSN: number;
    patientName: string;
    medicalProfessionalName: string;
    dateOfRecord: Date;
    diagnosis: string;
    treatment: string;
    medicationsPrescribed: string;
    testResults: string;
    followUpRecommendations?: string;
}


