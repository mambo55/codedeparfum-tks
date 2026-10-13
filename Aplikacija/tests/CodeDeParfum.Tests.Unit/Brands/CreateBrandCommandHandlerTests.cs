using System;
using System.Threading;
using System.Threading.Tasks;
using CodeDeParfum.Application.Features.Brands.Commands.CreateBrand;
using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Infrastructure.Repositories;
using CodeDeParfum.Tests.Unit.Common;
using NUnit.Framework;

namespace CodeDeParfum.Tests.Unit.Brands;

[TestFixture]
public class CreateBrandCommandHandlerTests : TestBase
{
    private Repository<Brand> _repository;
    private CreateBrandCommandHandler _handler;

    [SetUp]
    public void Init()
    {
        _repository = new Repository<Brand>(DbContext);
        _handler = new CreateBrandCommandHandler(_repository);
    }

    [Test]
    public async Task Handle_ValidRequest_ShouldCreateBrandAndReturnId()
    {
        // Arrange
        var command = new CreateBrandCommand { Name = "Dior" };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.EqualTo(Guid.Empty));
        var addedBrand = await DbContext.Brands.FindAsync(result);
        Assert.That(addedBrand, Is.Not.Null);
        Assert.That(addedBrand.Name, Is.EqualTo(command.Name));
    }

    [Test]
    public async Task Handle_EmptyName_ShouldStillCreateBrand()
    {
        // Arrange (Edge case)
        var command = new CreateBrandCommand { Name = "" };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.EqualTo(Guid.Empty));
        var addedBrand = await DbContext.Brands.FindAsync(result);
        Assert.That(addedBrand, Is.Not.Null);
        Assert.That(addedBrand.Name, Is.EqualTo(""));
    }

    [Test]
    public async Task Handle_DuplicateName_ShouldCreateBrand()
    {
        // Arrange (Validation/Specific case)
        var existingBrand = new Brand { Id = Guid.NewGuid(), Name = "Chanel" };
        DbContext.Brands.Add(existingBrand);
        await DbContext.SaveChangesAsync();

        var command = new CreateBrandCommand { Name = "Chanel" }; // No duplicate checking in handler

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.EqualTo(Guid.Empty));
        Assert.That(result, Is.Not.EqualTo(existingBrand.Id));
    }
}
