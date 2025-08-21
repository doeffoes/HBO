using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ITM.Dtos;
using Lionsgate_setup.src.model.Review;

namespace ITM.Mappers
{
    public static class ReviewMapper
    {
        public static ReviewsDto ToReviewDto(this Review reviewModel)
        {
            return new ReviewsDto
            {
                firstname = reviewModel.FirstName!,
                rating = reviewModel.Rating,
                message = reviewModel.Message,
                date = reviewModel.DateOfReview
            };
        }
    }
}