using System;
using System.Threading;
using System.Threading.Tasks;
using CodeDeParfum.Application.Features.Reviews.Commands;
using CodeDeParfum.Application.Interfaces;
using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Tests.Unit.Common;
using Moq;
using NUnit.Framework;

namespace CodeDeParfum.Tests.Unit.Reviews;

[TestFixture]
public class DeleteReviewCommandHandlerTests : TestBase
{
    private Mock<IAuthService> _authServiceMock;
    private DeleteReviewCommandHandler _handler;

    [SetUp]
    public void Init()
    {
        _authServiceMock = new Mock<IAuthService>();
        _handler = new DeleteReviewCommandHandler(DbContext, _authServiceMock.Object);
    }

    [Test]
    public async Task Handle_ExistingReviewByOwner_ShouldDeleteAndReturnTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var review = new Review
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            PerfumeId = Guid.NewGuid(),
            Rating = 5,
            Comment = "Great"
        };
        DbContext.Reviews.Add(review);
        await DbContext.SaveChangesAsync();

        var command = new DeleteReviewCommand
        {
            ReviewId = review.Id,
            UserId = userId,
            IsAdminOrModerator = false,
            IsAdmin = false
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.True);
        var deletedReview = await DbContext.Reviews.FindAsync(review.Id);
        Assert.That(deletedReview, Is.Null);
    }

    [Test]
    public async Task Handle_NonExistingReview_ShouldReturnFalse()
    {
        // Arrange (Edge case)
        var command = new DeleteReviewCommand
        {
            ReviewId = Guid.NewGuid(),
            UserId = Guid.NewGuid()
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public async Task Handle_NotOwnerAndNotAdmin_ShouldReturnFalse()
    {
        // Arrange (Validation case)
        var ownerId = Guid.NewGuid();
        var requestorId = Guid.NewGuid();

        var review = new Review
        {
            Id = Guid.NewGuid(),
            UserId = ownerId,
            PerfumeId = Guid.NewGuid(),
            Rating = 3,
            Comment = "Ok"
        };
        DbContext.Reviews.Add(review);
        await DbContext.SaveChangesAsync();

        var command = new DeleteReviewCommand
        {
            ReviewId = review.Id,
            UserId = requestorId,
            IsAdminOrModerator = false,
            IsAdmin = false
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.False);
        var notDeletedReview = await DbContext.Reviews.FindAsync(review.Id);
        Assert.That(notDeletedReview, Is.Not.Null); // Still in DB
    }
}
