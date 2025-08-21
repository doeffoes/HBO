using System;
using System.Threading.Tasks;
using ITM.Controllers;
using ITM.Interfaces;
using Lionsgate_setup.src.model.Review;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ITMTests.UnitTests.Controller
{
    public class ReviewControllerTests
    {
        private readonly ReviewController _reviewController;
        private readonly Mock<IReviewservice> _mockReviewService;
        private readonly Mock<ILogger<ReviewController>> _mockLogger;

        public ReviewControllerTests()
        {
            // Mock the IReviewservice dependency
            _mockReviewService = new Mock<IReviewservice>();

            // Mock the ILogger<ReviewController> dependency
            _mockLogger = new Mock<ILogger<ReviewController>>();

            // Create the controller and inject the mocks
            _reviewController = new ReviewController(_mockReviewService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task ReviewController_ReturnsOkResult()
        {
            // Arrange
            var review = new Review
            {
                ReviewId = 1,
                FirstName = "Joey",
                LastName = "Stam",
                Rating = 2,
                PatientBSN = 999999998,
                MedicalProfessionalBSN = 999999997,
                Message = "Ik wil kaas",
                DateOfReview = DateTime.Now
            };

            var respond = true;

            _mockReviewService.Setup(service => service.CreateReview(review)).ReturnsAsync(respond);

            // Act
            var result = await _reviewController.CreateReview(review);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedData = Assert.IsAssignableFrom<bool>(okResult.Value);
            Assert.Equal(respond, returnedData);
        }

        [Fact]
        public async Task ReviewController_BadRequest()
        {
            // Arrange
            var review = new Review
            {
                FirstName = "Joey",
                LastName = "Stam",
                Rating = 2,
                PatientBSN = 999999998,
                MedicalProfessionalBSN = 999999997,
                Message = "Ik wil kaas",
                DateOfReview = DateTime.Now
            };

            var respond = false;

            _mockReviewService.Setup(service => service.CreateReview(review)).ReturnsAsync(respond);

            // Act
            var result = await _reviewController.CreateReview(review);

            // Assert
            var badResult = Assert.IsType<BadRequestObjectResult>(result);
            var returnedData = Assert.IsAssignableFrom<string>(badResult.Value);
            Assert.Equal("Review could not be created", returnedData);
        }
    }
}
