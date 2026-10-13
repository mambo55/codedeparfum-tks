using System;
using System.Threading;
using System.Threading.Tasks;
using CodeDeParfum.Application.Features.Collections.Commands;
using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Enums;
using CodeDeParfum.Infrastructure.Repositories;
using CodeDeParfum.Tests.Unit.Common;
using NUnit.Framework;

namespace CodeDeParfum.Tests.Unit.Collections;

[TestFixture]
public class RemoveFromCollectionCommandHandlerTests : TestBase
{
    private CollectionRepository _repository;
    private RemoveFromCollectionCommandHandler _handler;

    [SetUp]
    public void Init()
    {
        _repository = new CollectionRepository(DbContext);
        _handler = new RemoveFromCollectionCommandHandler(_repository);
    }

    [Test]
    public async Task Handle_ExistingItem_ShouldRemoveAndReturnTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var perfumeId = Guid.NewGuid();
        
        var existingItem = new Collection
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            PerfumeId = perfumeId,
            Status = CollectionStatus.Owned,
            CreatedAt = DateTime.UtcNow
        };
        DbContext.Collections.Add(existingItem);
        await DbContext.SaveChangesAsync();

        var command = new RemoveFromCollectionCommand(userId, perfumeId);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.True);
        var removedItem = await DbContext.Collections.FindAsync(existingItem.Id);
        Assert.That(removedItem, Is.Null);
    }

    [Test]
    public async Task Handle_NonExistingItem_ShouldReturnFalse()
    {
        // Arrange
        var command = new RemoveFromCollectionCommand(Guid.NewGuid(), Guid.NewGuid());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public async Task Handle_ItemExistsForAnotherUser_ShouldReturnFalse()
    {
        // Arrange
        var actualUserId = Guid.NewGuid();
        var wrongUserId = Guid.NewGuid();
        var perfumeId = Guid.NewGuid();
        
        var existingItem = new Collection
        {
            Id = Guid.NewGuid(),
            UserId = actualUserId,
            PerfumeId = perfumeId,
            Status = CollectionStatus.Owned,
            CreatedAt = DateTime.UtcNow
        };
        DbContext.Collections.Add(existingItem);
        await DbContext.SaveChangesAsync();

        // Pass wrongUserId to command
        var command = new RemoveFromCollectionCommand(wrongUserId, perfumeId);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.False);
        var itemStillExists = await DbContext.Collections.FindAsync(existingItem.Id);
        Assert.That(itemStillExists, Is.Not.Null); // Should not be deleted
    }
}
