using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using ITM.Dtos;
using ITM.Interfaces;
using ITM.Mappers;
using Lionsgate_setup.src.model.Review;

namespace ITM.Service
{
    public class ReviewService : IReviewservice
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly ILogger<ReviewService> _logger;

        public ReviewService(IReviewRepository reviewRepository, ILogger<ReviewService> logger)
        {
            _reviewRepository = reviewRepository;
            _logger = logger;
        }

        public async Task<List<MedicalProfessionalDto>> GetMedicalProfessionals()
        {
            var medicalprofessional = await _reviewRepository.GetAllMedicalProfessionals();
            var medicalprofessionalDto = medicalprofessional.Select(mp => mp?.ToMedicalProfessionalDto()).ToList();
            return medicalprofessionalDto!;
        }

        public async Task<bool> CreateReview(Review reviewModel)
        {
            if (reviewModel == null)
            {
                return false;
            }

            return await _reviewRepository.CreateReview(reviewModel);
        }

        public async Task<List<ReviewsDto>> GetReviews(int bsn)
        {
            try
            {
                var reviews = await _reviewRepository.GetReviews(bsn);
                if (reviews == null)
                {
                    _logger.LogWarning("No reviews found for BSN: {BSN}", bsn);
                    return null; // Return null if no reviews are found
                }

                var reviewDTO = reviews.Select(r => r?.ToReviewDto()).ToList();
                return reviewDTO!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting reviews for BSN: {bsn}");
                throw;
            }
        }
    }
}