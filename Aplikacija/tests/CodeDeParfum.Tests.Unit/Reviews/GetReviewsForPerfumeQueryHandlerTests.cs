using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CodeDeParfum.Application.Features.Reviews.Queries;
using CodeDeParfum.Application.Interfaces;
using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Tests.Unit.Common;
using Moq;
using NUnit.Framework;

namespace CodeDeParfum.Tests.Unit.Reviews;

[TestFixture]
public class GetReviewsForPerfumeQueryHandlerTests : TestBase
{
    private Mock<IAuthService> _authServiceMock;
    private GetReviewsForPerfumeQueryHandler _handler;

    [SetUp]
    public void Init()
    {
        _authServiceMock = new Mock<IAuthService>();
        _handler = new GetReviewsForPerfumeQueryHandler(DbContext, _authServiceMock.Object);
    }

    [Test]
    public async Task Handle_ReviewsExist_ShouldReturnMappedDtosWithAuthInfo()
    {
        // Arrange
        var perfumeId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        
        var review = new Review
        {
            Id = Guid.NewGuid(),
            PerfumeId = perfumeId,
            UserId = userId,
            Rating = 4,
            Comment = "Good",
            CreatedAt = DateTime.UtcNow
        };
        DbContext.Reviews.Add(review);
        await DbContext.SaveChangesAsync();

        _authServiceMock.Setup(s => s.GetUserNameAsync(userId)).ReturnsAsync("TestUser");
        _authServiceMock.Setup(s => s.IsUserStaffAsync(userId)).ReturnsAsync(true);

        var query = new GetReviewsForPerfumeQuery(perfumeId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(1));
        
        var dto = result.First();
        Assert.That(dto.Id, Is.EqualTo(review.Id));
        Assert.That(dto.UserName, Is.EqualTo("TestUser"));
        Assert.That(dto.IsStaff, Is.True);
    }

    [Test]
    public async Task Handle_NoReviews_ShouldReturnEmptyList()
    {
        // Arrange (Edge case)
        var query = new GetReviewsForPerfumeQuery(Guid.NewGuid());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task Handle_MultipleReviews_ShouldReturnInDescendingOrder()
    {
        // Arrange (Validation case)
        var perfumeId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var oldReview = new Review
        {
            Id = Guid.NewGuid(),
            PerfumeId = perfumeId,
            UserId = userId,
            Rating = 2,
            Comment = "Old",
            CreatedAt = DateTime.UtcNow.AddDays(-2)
        };

        var newReview = new Review
        {
            Id = Guid.NewGuid(),
            PerfumeId = perfumeId,
            UserId = userId,
            Rating = 5,
            Comment = "New",
            CreatedAt = DateTime.UtcNow
        };

        DbContext.Reviews.AddRange(oldReview, newReview);
        await DbContext.SaveChangesAsync();

        _authServiceMock.Setup(s => s.GetUserNameAsync(It.IsAny<Guid>())).ReturnsAsync("User");
        _authServiceMock.Setup(s => s.IsUserStaffAsync(It.IsAny<Guid>())).ReturnsAsync(false);

        var query = new GetReviewsForPerfumeQuery(perfumeId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result[0].Id, Is.EqualTo(newReview.Id)); // Newest should be first
        Assert.That(result[1].Id, Is.EqualTo(oldReview.Id));
    }
}
