using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using CodeDeParfum.Application.DTOs;
using CodeDeParfum.Application.Features.Collections.Queries;
using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Domain.Enums;
using CodeDeParfum.Infrastructure.Repositories;
using CodeDeParfum.Tests.Unit.Common;
using Moq;
using NUnit.Framework;

namespace CodeDeParfum.Tests.Unit.Collections;

[TestFixture]
public class GetMyCollectionQueryHandlerTests : TestBase
{
    private CollectionRepository _repository;
    private Mock<IMapper> _mapperMock;
    private GetMyCollectionQueryHandler _handler;

    [SetUp]
    public void Init()
    {
        _repository = new CollectionRepository(DbContext);
        _mapperMock = new Mock<IMapper>();
        _handler = new GetMyCollectionQueryHandler(_repository, _mapperMock.Object);
    }

    [Test]
    public async Task Handle_UserHasCollection_ShouldReturnMappedDtos()
    {
        // Arrange
        var userId = Guid.NewGuid();
        
        var collectionItem = new Collection
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            PerfumeId = Guid.NewGuid(),
            Status = CollectionStatus.Owned,
            CreatedAt = DateTime.UtcNow
        };
        DbContext.Collections.Add(collectionItem);
        await DbContext.SaveChangesAsync();

        var query = new GetMyCollectionQuery(userId);
        var expectedDtoList = new List<CollectionItemDto> { new CollectionItemDto() };

        _mapperMock.Setup(m => m.Map<IReadOnlyList<CollectionItemDto>>(It.IsAny<IReadOnlyList<Collection>>()))
            .Returns(expectedDtoList);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result, Is.EqualTo(expectedDtoList));
    }

    [Test]
    public async Task Handle_UserHasNoCollection_ShouldReturnEmptyList()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var query = new GetMyCollectionQuery(userId);
        var expectedDtoList = new List<CollectionItemDto>();

        _mapperMock.Setup(m => m.Map<IReadOnlyList<CollectionItemDto>>(It.IsAny<IReadOnlyList<Collection>>()))
            .Returns(expectedDtoList);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task Handle_VerifyMapperIsCalled_WithCorrectData()
    {
        // Arrange (Validation case)
        var userId = Guid.NewGuid();
        var collectionItem = new Collection
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            PerfumeId = Guid.NewGuid(),
            Status = CollectionStatus.Wanted,
            CreatedAt = DateTime.UtcNow
        };
        DbContext.Collections.Add(collectionItem);
        await DbContext.SaveChangesAsync();

        var query = new GetMyCollectionQuery(userId);

        _mapperMock.Setup(m => m.Map<IReadOnlyList<CollectionItemDto>>(It.IsAny<IReadOnlyList<Collection>>()))
            .Returns(new List<CollectionItemDto>());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _mapperMock.Verify(m => m.Map<IReadOnlyList<CollectionItemDto>>(It.Is<IReadOnlyList<Collection>>(c => c.Count == 1 && c[0].UserId == userId)), Times.Once);
    }
}
