using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ITM.Dtos;
using Lionsgate_setup.src.model.Review;
using Microsoft.AspNetCore.Mvc;

namespace ITM.Interfaces
{
    public interface IReviewservice
    {
        Task<bool> CreateReview(Review reviewModel);
        Task<List<MedicalProfessionalDto>> GetMedicalProfessionals();
        Task<List<ReviewsDto>> GetReviews(int bsn);
    }
}