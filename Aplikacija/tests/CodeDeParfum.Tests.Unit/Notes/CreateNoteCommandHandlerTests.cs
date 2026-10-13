using System;
using System.Threading;
using System.Threading.Tasks;
using CodeDeParfum.Application.Features.Notes.Commands.CreateNote;
using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Infrastructure.Repositories;
using CodeDeParfum.Tests.Unit.Common;
using NUnit.Framework;

namespace CodeDeParfum.Tests.Unit.Notes;

[TestFixture]
public class CreateNoteCommandHandlerTests : TestBase
{
    private Repository<Note> _repository;
    private CreateNoteCommandHandler _handler;

    [SetUp]
    public void Init()
    {
        _repository = new Repository<Note>(DbContext);
        _handler = new CreateNoteCommandHandler(_repository);
    }

    [Test]
    public async Task Handle_ValidRequest_ShouldCreateNoteAndReturnId()
    {
        // Arrange
        var command = new CreateNoteCommand { Name = "Vanilla" };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.EqualTo(Guid.Empty));
        var addedNote = await DbContext.Notes.FindAsync(result);
        Assert.That(addedNote, Is.Not.Null);
        Assert.That(addedNote.Name, Is.EqualTo(command.Name));
    }

    [Test]
    public async Task Handle_EmptyName_ShouldStillCreateNote()
    {
        // Arrange (Edge case)
        var command = new CreateNoteCommand { Name = "" };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.EqualTo(Guid.Empty));
        var addedNote = await DbContext.Notes.FindAsync(result);
        Assert.That(addedNote, Is.Not.Null);
        Assert.That(addedNote.Name, Is.EqualTo(""));
    }

    [Test]
    public async Task Handle_DuplicateName_ShouldCreateNote()
    {
        // Arrange (Validation/Specific case)
        var existingNote = new Note { Id = Guid.NewGuid(), Name = "Musk" };
        DbContext.Notes.Add(existingNote);
        await DbContext.SaveChangesAsync();

        var command = new CreateNoteCommand { Name = "Musk" }; // No duplicate check in handler

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.EqualTo(Guid.Empty));
        Assert.That(result, Is.Not.EqualTo(existingNote.Id));
    }
}
