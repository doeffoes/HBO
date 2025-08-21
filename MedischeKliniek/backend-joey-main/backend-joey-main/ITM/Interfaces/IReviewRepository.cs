using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ITM.Dtos;
using Lionsgate_setup.src.model.MedicalProfessionals;
using Lionsgate_setup.src.model.Review;

namespace ITM.Interfaces
{
    public interface IReviewRepository
    {
        Task<List<MedicalProfessional?>> GetAllMedicalProfessionals();
        Task<bool> CreateReview(Review reviewModel);
        Task<List<Review>> GetReviews(int bsn);
    }
}