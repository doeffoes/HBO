using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using ITM.Helpers;
using ITM.Interfaces;
using ITM.Models.Models;
using Lionsgate_setup.src.model;
using Lionsgate_setup.src.model.Prescription;
using Microsoft.EntityFrameworkCore;

namespace ITM.Repository
{
    public class PatientRepository : IPatientRepository

    {
        private readonly ApplicationDBContext _context;

        public PatientRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<PaginatedList<Prescription?>> FindByIdAsync(int BSN, QueryObject queryObject)
        {
            var prescriptions = await _context.Prescriptions
            .Skip((queryObject.PageNumber - 1) * queryObject.PageSize)
            .Take(queryObject.PageSize)
            .Include(p => p.Medication)
            .Include(mp => mp.MedicalProfessional)
            .Include(a => a.Patient)
            .ThenInclude(u => u.User)
            .Where(p => p.Patient.BSN == BSN)
            .ToListAsync();

            var count = await _context.Prescriptions.CountAsync();
            var totalPages = (int)Math.Ceiling(count / (double)queryObject.PageSize);

            return new PaginatedList<Prescription>(prescriptions, queryObject.PageNumber, totalPages);

        }
    }
}