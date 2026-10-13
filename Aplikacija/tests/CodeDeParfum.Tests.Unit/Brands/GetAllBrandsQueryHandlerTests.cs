using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using CodeDeParfum.Application.DTOs;
using CodeDeParfum.Application.Features.Common.Queries;
using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Infrastructure.Repositories;
using CodeDeParfum.Tests.Unit.Common;
using Moq;
using NUnit.Framework;

namespace CodeDeParfum.Tests.Unit.Brands;

[TestFixture]
public class GetAllBrandsQueryHandlerTests : TestBase
{
    private Repository<Brand> _repository;
    private Mock<IMapper> _mapperMock;
    private GetAllBrandsQueryHandler _handler;

    [SetUp]
    public void Init()
    {
        _repository = new Repository<Brand>(DbContext);
        _mapperMock = new Mock<IMapper>();
        _handler = new GetAllBrandsQueryHandler(_repository, _mapperMock.Object);
    }

    [Test]
    public async Task Handle_WithExistingBrands_ShouldReturnMappedDtos()
    {
        // Arrange
        var brand1 = new Brand { Id = Guid.NewGuid(), Name = "Gucci" };
        var brand2 = new Brand { Id = Guid.NewGuid(), Name = "Prada" };
        DbContext.Brands.AddRange(brand1, brand2);
        await DbContext.SaveChangesAsync();

        var query = new GetAllBrandsQuery();
        var expectedDtos = new List<BrandDto>
        {
            new BrandDto { Id = brand1.Id, Name = brand1.Name },
            new BrandDto { Id = brand2.Id, Name = brand2.Name }
        };

        _mapperMock.Setup(m => m.Map<IReadOnlyList<BrandDto>>(It.IsAny<IReadOnlyList<Brand>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result, Is.EqualTo(expectedDtos));
    }

    [Test]
    public async Task Handle_NoBrands_ShouldReturnEmptyList()
    {
        // Arrange (Edge case)
        var query = new GetAllBrandsQuery();

        _mapperMock.Setup(m => m.Map<IReadOnlyList<BrandDto>>(It.IsAny<IReadOnlyList<Brand>>()))
            .Returns(new List<BrandDto>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task Handle_VerifyMapperCall_ShouldPassCorrectEntities()
    {
        // Arrange (Validation/Specific case)
        var brand = new Brand { Id = Guid.NewGuid(), Name = "Tom Ford" };
        DbContext.Brands.Add(brand);
        await DbContext.SaveChangesAsync();

        var query = new GetAllBrandsQuery();
        
        _mapperMock.Setup(m => m.Map<IReadOnlyList<BrandDto>>(It.IsAny<IReadOnlyList<Brand>>()))
            .Returns(new List<BrandDto>());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _mapperMock.Verify(m => m.Map<IReadOnlyList<BrandDto>>(It.Is<IReadOnlyList<Brand>>(b => b.Count == 1 && b[0].Id == brand.Id)), Times.Once);
    }
}
