using System;
using System.Threading;
using System.Threading.Tasks;
using CodeDeParfum.Application.Features.Reviews.Commands;
using CodeDeParfum.Tests.Unit.Common;
using NUnit.Framework;

namespace CodeDeParfum.Tests.Unit.Reviews;

[TestFixture]
public class AddReviewCommandHandlerTests : TestBase
{
    private AddReviewCommandHandler _handler;

    [SetUp]
    public void Init()
    {
        _handler = new AddReviewCommandHandler(DbContext);
    }

    [Test]
    public async Task Handle_ValidRequest_ShouldAddReviewAndReturnId()
    {
        // Arrange
        var command = new AddReviewCommand
        {
            PerfumeId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Rating = 5,
            Comment = "Odlican parfem!"
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.EqualTo(Guid.Empty));
        var addedReview = await DbContext.Reviews.FindAsync(result);
        Assert.That(addedReview, Is.Not.Null);
        Assert.That(addedReview.PerfumeId, Is.EqualTo(command.PerfumeId));
        Assert.That(addedReview.Rating, Is.EqualTo(command.Rating));
        Assert.That(addedReview.Comment, Is.EqualTo(command.Comment));
    }

    [Test]
    public async Task Handle_WithEmptyComment_ShouldAddReview()
    {
        // Arrange (Edge case)
        var command = new AddReviewCommand
        {
            PerfumeId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Rating = 4,
            Comment = ""
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.EqualTo(Guid.Empty));
        var addedReview = await DbContext.Reviews.FindAsync(result);
        Assert.That(addedReview, Is.Not.Null);
        Assert.That(addedReview.Comment, Is.EqualTo(""));
    }

    [Test]
    public async Task Handle_ValidRequest_ShouldSetCreatedAtTimestamp()
    {
        // Arrange (Validation/Specific case)
        var command = new AddReviewCommand
        {
            PerfumeId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Rating = 3,
            Comment = "Ok"
        };
        var beforeAction = DateTime.UtcNow;

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        var addedReview = await DbContext.Reviews.FindAsync(result);
        Assert.That(addedReview, Is.Not.Null);
        Assert.That(addedReview.CreatedAt, Is.GreaterThanOrEqualTo(beforeAction).And.LessThanOrEqualTo(DateTime.UtcNow));
    }
}
