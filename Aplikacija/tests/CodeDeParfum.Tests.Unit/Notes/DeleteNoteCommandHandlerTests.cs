using System;
using System.Threading;
using System.Threading.Tasks;
using CodeDeParfum.Application.Features.Notes.Commands.DeleteNote;
using CodeDeParfum.Domain.Entities;
using CodeDeParfum.Infrastructure.Repositories;
using CodeDeParfum.Tests.Unit.Common;
using NUnit.Framework;

namespace CodeDeParfum.Tests.Unit.Notes;

[TestFixture]
public class DeleteNoteCommandHandlerTests : TestBase
{
    private Repository<Note> _repository;
    private DeleteNoteCommandHandler _handler;

    [SetUp]
    public void Init()
    {
        _repository = new Repository<Note>(DbContext);
        _handler = new DeleteNoteCommandHandler(_repository);
    }

    [Test]
    public async Task Handle_ExistingNote_ShouldDeleteAndReturnTrue()
    {
        // Arrange
        var note = new Note { Id = Guid.NewGuid(), Name = "Lavender" };
        DbContext.Notes.Add(note);
        await DbContext.SaveChangesAsync();

        var command = new DeleteNoteCommand(note.Id);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.True);
        var deletedNote = await DbContext.Notes.FindAsync(note.Id);
        Assert.That(deletedNote, Is.Null);
    }

    [Test]
    public async Task Handle_NonExistingNote_ShouldReturnFalse()
    {
        // Arrange (Edge case)
        var command = new DeleteNoteCommand(Guid.NewGuid());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public async Task Handle_EmptyId_ShouldReturnFalse()
    {
        // Arrange (Validation/Specific case)
        var command = new DeleteNoteCommand(Guid.Empty);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.That(result, Is.False);
    }
}
