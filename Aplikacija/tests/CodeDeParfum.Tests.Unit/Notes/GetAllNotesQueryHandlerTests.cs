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

namespace CodeDeParfum.Tests.Unit.Notes;

[TestFixture]
public class GetAllNotesQueryHandlerTests : TestBase
{
    private Repository<Note> _repository;
    private Mock<IMapper> _mapperMock;
    private GetAllNotesQueryHandler _handler;

    [SetUp]
    public void Init()
    {
        _repository = new Repository<Note>(DbContext);
        _mapperMock = new Mock<IMapper>();
        _handler = new GetAllNotesQueryHandler(_repository, _mapperMock.Object);
    }

    [Test]
    public async Task Handle_WithExistingNotes_ShouldReturnMappedDtos()
    {
        // Arrange
        var note1 = new Note { Id = Guid.NewGuid(), Name = "Oud" };
        var note2 = new Note { Id = Guid.NewGuid(), Name = "Sandalwood" };
        DbContext.Notes.AddRange(note1, note2);
        await DbContext.SaveChangesAsync();

        var query = new GetAllNotesQuery();
        var expectedDtos = new List<NoteDto>
        {
            new NoteDto { Id = note1.Id, Name = note1.Name },
            new NoteDto { Id = note2.Id, Name = note2.Name }
        };

        _mapperMock.Setup(m => m.Map<IReadOnlyList<NoteDto>>(It.IsAny<IReadOnlyList<Note>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result, Is.EqualTo(expectedDtos));
    }

    [Test]
    public async Task Handle_NoNotes_ShouldReturnEmptyList()
    {
        // Arrange (Edge case)
        var query = new GetAllNotesQuery();

        _mapperMock.Setup(m => m.Map<IReadOnlyList<NoteDto>>(It.IsAny<IReadOnlyList<Note>>()))
            .Returns(new List<NoteDto>());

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
        var note = new Note { Id = Guid.NewGuid(), Name = "Bergamot" };
        DbContext.Notes.Add(note);
        await DbContext.SaveChangesAsync();

        var query = new GetAllNotesQuery();
        
        _mapperMock.Setup(m => m.Map<IReadOnlyList<NoteDto>>(It.IsAny<IReadOnlyList<Note>>()))
            .Returns(new List<NoteDto>());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        _mapperMock.Verify(m => m.Map<IReadOnlyList<NoteDto>>(It.Is<IReadOnlyList<Note>>(n => n.Count == 1 && n[0].Id == note.Id)), Times.Once);
    }
}
