using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using ITM.Dtos;
using ITM.Interfaces;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Lionsgate_setup.src.model.Review;
using Microsoft.EntityFrameworkCore;

namespace ITM.Repository
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly ApplicationDBContext _context;
        private readonly ILogger<ReviewRepository> _logger;

        public ReviewRepository(
            ApplicationDBContext context,
            ILogger<ReviewRepository> logger
        )
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> CreateReview(Review reviewModel)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.BSN == reviewModel.PatientBSN);
            if (user == null)
            {
                _logger.LogWarning("patientBSN doesn't equal to a user");
                return false;
            }
            if (reviewModel == null)
            {
                _logger.LogWarning("reviewModel is null");
                return false;
            }

            await _context.Reviews.AddAsync(reviewModel);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<MedicalProfessional?>> GetAllMedicalProfessionals()
        {
            var MedicalProfessionals = await _context.MedicalProfessionals
            .Include(mp => mp.User)
            .ToListAsync();

            if (MedicalProfessionals.Count == 0)
            {
                _logger.LogWarning("no medicalprofessionals have been found");
            }

            return MedicalProfessionals!;
        }

        public async Task<List<Review>> GetReviews(int bsn)
        {
            try
            {
                var reviews = await _context.Reviews
                    .Where(r => r.MedicalProfessionalBSN == bsn)
                    .ToListAsync();

                if (reviews.Count == 0)
                {
                    _logger.LogWarning("No reviews found for BSN: {BSN}", bsn);
                    return null; // Return null if no reviews are found
                }

                return reviews;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting reviews for BSN: {BSN}", bsn);
                throw;
            }
        }
    }
}