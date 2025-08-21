
using DataAccess.Entities.MedicalRecord;
using DataAccess.Repositories.Interfaces;
using DataAccess.DbConnection;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.MedicalRecordRepo;

public class MedicalRecordRepository(AppDbContext context) : IMedicalRecordRepository
{
    private readonly AppDbContext _context = context;

    public async Task<List<MedicalRecord>> GetAllMedicalRecords()
    {
        return await _context.MedicalRecords!
            .Include(mr => mr.Patient)
                .ThenInclude(p => p.User)
            .Include(mr => mr.MedicalProfessional)
                .ThenInclude(mp => mp.User)
            .ToListAsync();
    }

    public async Task<MedicalRecord?> GetMedicalRecordByPatientBSN(int patientBSN)
    {
        return await _context.MedicalRecords!
        .Include(mr => mr.Patient)
            .ThenInclude(p => p.User)
        .Include(mr => mr.MedicalProfessional)
            .ThenInclude(mp => mp.User)
        .FirstOrDefaultAsync(mr => mr.Patient.BSN == patientBSN);
    }
}
