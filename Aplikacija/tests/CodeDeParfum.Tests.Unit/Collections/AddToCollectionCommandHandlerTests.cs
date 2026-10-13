using System;
using System.Threading;
using System.Threading.Tasks;
using CodeDeParfum.Application.Features.Collections.Commands.CreateCollection;
using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Enums;
using CodeDeParfum.Infrastructure.Repositories;
using CodeDeParfum.Tests.Unit.Common;
using NUnit.Framework;

namespace CodeDeParfum.Tests.Unit.Collections;

[TestFixture]
public class AddToCollectionCommandHandlerTests : TestBase
{
    private CollectionRepository _repository;
    private AddToCollectionCommandHandler _handler;

    [SetUp]
    public void Init()
    {
        _repository = new CollectionRepository(DbContext);
        _handler = new AddToCollectionCommandHandler(_repository);
    }

    [Test]
    public async Task Handle_NewItem_ShouldAddAndReturnId()
    {
        // Arrange
        var command = new AddToCollectionCommand
        {
            UserId = Guid.NewGuid(),
            PerfumeId = Guid.NewGuid(),
            Status = CollectionStatus.Owned
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.EqualTo(Guid.Empty));
        var addedItem = await DbContext.Collections.FindAsync(result);
        Assert.That(addedItem, Is.Not.Null);
        Assert.That(addedItem.UserId, Is.EqualTo(command.UserId));
        Assert.That(addedItem.PerfumeId, Is.EqualTo(command.PerfumeId));
    }

    [Test]
    public async Task Handle_ExistingItem_ShouldUpdateStatus()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var perfumeId = Guid.NewGuid();
        
        var existingItem = new Collection
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            PerfumeId = perfumeId,
            Status = CollectionStatus.Wanted,
            CreatedAt = DateTime.UtcNow
        };
        DbContext.Collections.Add(existingItem);
        await DbContext.SaveChangesAsync();

        var command = new AddToCollectionCommand
        {
            UserId = userId,
            PerfumeId = perfumeId,
            Status = CollectionStatus.Owned
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.EqualTo(existingItem.Id));
        var updatedItem = await DbContext.Collections.FindAsync(result);
        Assert.That(updatedItem.Status, Is.EqualTo(CollectionStatus.Owned));
        Assert.That(updatedItem.UpdatedAt, Is.Not.Null);
    }

    [Test]
    public async Task Handle_SameStatus_ShouldStillUpdateTimestamp()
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
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };
        DbContext.Collections.Add(existingItem);
        await DbContext.SaveChangesAsync();

        var command = new AddToCollectionCommand
        {
            UserId = userId,
            PerfumeId = perfumeId,
            Status = CollectionStatus.Owned
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.EqualTo(existingItem.Id));
        var updatedItem = await DbContext.Collections.FindAsync(result);
        Assert.That(updatedItem.UpdatedAt, Is.Not.Null);
    }
}
