using DataAccess.DbConnection;
using Microsoft.EntityFrameworkCore;
using DataAccess.Repositories.Interfaces;
namespace DataAccess.Repositories.MedicalProfessional;

public class MedicalProfessionalRepository(AppDbContext context) : IMedicalProfessionalRepository
{
    private readonly AppDbContext? _context = context;

    public async Task<List<Entities.MedicalProfessional.MedicalProfessional>> GetMedicalProfessionalsByPatientBSN(int patientBSN)
    {
        return await _context!.MedicalProfessionals!
            .Include(mp => mp.User)
            .Where(mp => _context.Patients!.Any(p => p.BSN == patientBSN && p.Physician.BSN == mp.BSN))
            .ToListAsync();
    }
}

