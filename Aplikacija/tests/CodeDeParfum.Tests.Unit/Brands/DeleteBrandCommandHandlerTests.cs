using System;
using System.Threading;
using System.Threading.Tasks;
using CodeDeParfum.Application.Features.Brands.Commands.DeleteBrand;
using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Infrastructure.Repositories;
using CodeDeParfum.Tests.Unit.Common;
using NUnit.Framework;

namespace CodeDeParfum.Tests.Unit.Brands;

[TestFixture]
public class DeleteBrandCommandHandlerTests : TestBase
{
    private Repository<Brand> _repository;
    private DeleteBrandCommandHandler _handler;

    [SetUp]
    public void Init()
    {
        _repository = new Repository<Brand>(DbContext);
        _handler = new DeleteBrandCommandHandler(_repository);
    }

    [Test]
    public async Task Handle_ExistingBrand_ShouldDeleteAndReturnTrue()
    {
        // Arrange
        var brand = new Brand { Id = Guid.NewGuid(), Name = "Versace" };
        DbContext.Brands.Add(brand);
        await DbContext.SaveChangesAsync();

        var command = new DeleteBrandCommand(brand.Id);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.True);
        var deletedBrand = await DbContext.Brands.FindAsync(brand.Id);
        Assert.That(deletedBrand, Is.Null);
    }

    [Test]
    public async Task Handle_NonExistingBrand_ShouldReturnFalse()
    {
        // Arrange (Edge case)
        var command = new DeleteBrandCommand(Guid.NewGuid());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public async Task Handle_EmptyId_ShouldReturnFalse()
    {
        // Arrange (Validation/Specific case)
        var command = new DeleteBrandCommand(Guid.Empty);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.False);
    }
}
