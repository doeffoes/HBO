export interface ReviewProfessional {
    BIGNumber: number;
    yearsOfExperience: number;
    user: {
        bsn: number,
        firstName: string,
        middlename: string,
        lastName: string,
        dateOfBirth: string,
    }
}