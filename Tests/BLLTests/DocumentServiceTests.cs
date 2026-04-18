using Moq;
using NUnit.Framework.Internal;
using BusinessLogic.Interfaces;
using BusinessLogic.Services;
using BusinessLogic.Models;
using DataAccess.Interfaces;
using DataAccess.Entities;
using AutoMapper;
using BusinessLogic;
using BusinessLogic.Validation;

namespace Tests.BLLTests;

public class DocumentServiceTests
{
    [Test]
    public async Task DocumentServiceGetAllReturnsTestModels()
    {
        // Arrange
        var expected = GetTestDocumentsModels().ToList();
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork
            .Setup(m => m.DocumentRepository.GetFilteredAsync(f => true))
            .ReturnsAsync(GetTestDocumentsEntities().AsQueryable);
        IDocumentService documentService = new DocumentService(mockUnitOfWork.Object, CreateMapperProfile());

        //Act
        var actual = (await documentService.GetAllAsync()).ToList();

        //Assert
        for (int i = 0; i < actual.Count; i++)
        {
            Assert.That(actual[i].Id, Is.EqualTo(expected[i].Id));
            Assert.That(actual[i].TemplateId, Is.EqualTo(expected[i].TemplateId));
            Assert.That(actual[i].UserId, Is.EqualTo(expected[i].UserId));
            Assert.That(actual[i].Name, Is.EqualTo(expected[i].Name));
            Assert.That(actual[i].CreatedAt, Is.EqualTo(expected[i].CreatedAt));
            Assert.That(actual[i].UpdatedAt, Is.EqualTo(expected[i].UpdatedAt));
        }
    }


    [Test]
    public async Task DocumentServiceGetByIdAsyncReturnsTestModel()
    {
        // Arrange
        var expected = GetTestDocumentsModels().First();
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork
            .Setup(m => m.DocumentRepository.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(GetTestDocumentsEntities().First);
        IDocumentService bookService = new DocumentService(mockUnitOfWork.Object, CreateMapperProfile());

        //Act
        var actual = await bookService.GetByIdAsync(Guid.Parse("84d29559-4c0c-4fd0-8d86-403347401f4c"));

        //Assert
        Assert.That(actual.Id, Is.EqualTo(expected.Id));
        Assert.That(actual.TemplateId, Is.EqualTo(expected.TemplateId));
        Assert.That(actual.UserId, Is.EqualTo(expected.UserId));
        Assert.That(actual.Name, Is.EqualTo(expected.Name));
        Assert.That(actual.CreatedAt, Is.EqualTo(expected.CreatedAt));
        Assert.That(actual.UpdatedAt, Is.EqualTo(expected.UpdatedAt));
    }

    [Test]
    public void DocumentServiceGetByIdAsyncThrowsNotFoundExceptionWhenDocumentNotFound()
    {
        // Arrange
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork.Setup(x => x.DocumentRepository.GetByIdAsync(It.IsAny<Guid>()));
        IDocumentService bookService = new DocumentService(mockUnitOfWork.Object, CreateMapperProfile());

        // Assert
        _ = Assert.ThrowsAsync<NotFoundException>(() => bookService.GetByIdAsync(Guid.Parse("13e47e88-f63c-4e26-b7db-b9594b5c4e9e")));
    }

    [Test]
    public async Task DocumentServiceAddAsyncAddsModel()
    {
        //Arrange
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork.Setup(x => x.DocumentRepository.AddAsync(It.IsAny<Document>()));
        IDocumentService documentService = new DocumentService(mockUnitOfWork.Object, CreateMapperProfile());
        var document = new DocumentCreateRequest
        {
            UserId = Guid.Parse("c48b8534-5840-4b36-b383-c731d3865db4"),
            TemplateId = Guid.Parse("460ca88f-f56c-4d50-a29f-30b12e1a124a"),
            Name = "NewName",
        };

        //Act
        await documentService.AddAsync(document);

        //Assert
        mockUnitOfWork.Verify(x => x.DocumentRepository.AddAsync(It.Is<Document>(b => b.UserId == document.UserId && b.TemplateId == document.TemplateId && b.Name == document.Name)), Times.Once);
        mockUnitOfWork.Verify(x => x.SaveAsync(), Times.Once);
    }

    [Test]
    public void DocumentServiceAddAsyncThrowsServiceExceptionWithEmptyName()
    {
        // Arrange
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork.Setup(x => x.DocumentRepository.AddAsync(It.IsAny<Document>()));
        IDocumentService bookService = new DocumentService(mockUnitOfWork.Object, CreateMapperProfile());
        var document = new DocumentCreateRequest
        {
            UserId = Guid.Parse("a0eab583-43df-417e-a87c-2b7091aa948a"),
            TemplateId = Guid.Parse("460ca88f-f56c-4d50-a29f-30b12e1a124a"),
            Name = "",
        };

        // Assert
        _ = Assert.ThrowsAsync<ServiceException>(() => bookService.AddAsync(document));
    }

    [TestCase("84d29559-4c0c-4fd0-8d86-403347401f4c")]
    [TestCase("3922640e-9046-4b45-be7e-7bd3309ea2c8")]
    public async Task DocumentServiceDeleteByIdAsyncDeletesDocument(string documentId)
    {
        //Arrange
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork
            .Setup(m => m.DocumentRepository.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(GetTestDocumentsEntities().First);
        _ = mockUnitOfWork.Setup(x => x.DocumentRepository.DeleteByIdAsync(It.IsAny<Guid>()));
        IDocumentService documentService = new DocumentService(mockUnitOfWork.Object, CreateMapperProfile());

        //Act
        await documentService.DeleteByIdAsync(Guid.Parse(documentId));

        //Assert
        mockUnitOfWork.Verify(x => x.DocumentRepository.DeleteByIdAsync(Guid.Parse(documentId)), Times.Once);
        mockUnitOfWork.Verify(x => x.SaveAsync(), Times.Once);
    }

    [Test]
    public async Task DocumentServiceUpdateAsyncUpdatesDocument()
    {
        //Arrange
        var document = new DocumentUpdateRequest
        {
            Id = Guid.Parse("84d29559-4c0c-4fd0-8d86-403347401f4c"),
            UserId = Guid.Parse("c48b8534-5840-4b36-b383-c731d3865db4"),
            Name = "ChangedName",
        };
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork
            .Setup(m => m.DocumentRepository.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(GetTestDocumentsEntities().First);
        _ = mockUnitOfWork.Setup(x => x.DocumentRepository.UpdateAsync(It.IsAny<Document>()));
        IDocumentService documentService = new DocumentService(mockUnitOfWork.Object, CreateMapperProfile());

        //Act
        await documentService.UpdateAsync(document);

        //Assert
        mockUnitOfWork.Verify(x => x.DocumentRepository.UpdateAsync(It.Is<Document>(b => b.UserId == document.UserId && b.Name == document.Name)), Times.Once);
        mockUnitOfWork.Verify(x => x.SaveAsync(), Times.Once);
    }

    [Test]
    public void DocumentServiceUpdateAsyncThrowsNotFoundExceptionWhenDocumentNotFound()
    {
        // Arrange
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork.Setup(x => x.DocumentRepository.UpdateAsync(It.IsAny<Document>()));
        IDocumentService bookService = new DocumentService(mockUnitOfWork.Object, CreateMapperProfile());
        var document = new DocumentUpdateRequest
        {
            Id = Guid.Parse("13e47e88-f63c-4e26-b7db-b9594b5c4e9e"),
            UserId = Guid.Parse("c48b8534-5840-4b36-b383-c731d3865db4"),
            Name = "ChangedName",
        };

        // Assert
        _ = Assert.ThrowsAsync<NotFoundException>(() => bookService.UpdateAsync(document));
    }


    [Test]
    public void DocumentServiceUpdateAsyncThrowsServiceExceptionWithEmptyName()
    {
        // Arrange
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork.Setup(x => x.DocumentRepository.UpdateAsync(It.IsAny<Document>()));
        IDocumentService bookService = new DocumentService(mockUnitOfWork.Object, CreateMapperProfile());
        var document = new DocumentUpdateRequest
        {
            Id = Guid.Parse("84d29559-4c0c-4fd0-8d86-403347401f4c"),
            UserId = Guid.Parse("c48b8534-5840-4b36-b383-c731d3865db4"),
            Name = "",
        };

        // Assert
        _ = Assert.ThrowsAsync<ServiceException>(() => bookService.UpdateAsync(document));
    }

    private IEnumerable<DocumentDto> GetTestDocumentsModels()
    {
        return
        [
            new DocumentDto
            {
                Id = Guid.Parse("84d29559-4c0c-4fd0-8d86-403347401f4c"),
                TemplateId = Guid.Parse("460ca88f-f56c-4d50-a29f-30b12e1a124a"),
                UserId = Guid.Parse("c48b8534-5840-4b36-b383-c731d3865db4"),
                Name = "Name 1",
                CreatedAt = DateTime.MinValue,
                UpdatedAt = DateTime.MinValue,
            },
            new DocumentDto
            {
                Id = Guid.Parse("3922640e-9046-4b45-be7e-7bd3309ea2c8"),
                TemplateId = Guid.Parse("6268b415-181a-4e35-8548-128299c21d67"),
                UserId = Guid.Parse("badf6df6-3bbc-4255-ab62-5d0359547839"),
                Name = "Name 2",
                CreatedAt = DateTime.MinValue,
                UpdatedAt = DateTime.MinValue,
            },
        ];
    }


    private List<Document> GetTestDocumentsEntities()
    {
        return
        [
            new Document
            {
                Id = Guid.Parse("84d29559-4c0c-4fd0-8d86-403347401f4c"),
                TemplateId = Guid.Parse("460ca88f-f56c-4d50-a29f-30b12e1a124a"),
                UserId = Guid.Parse("c48b8534-5840-4b36-b383-c731d3865db4"),
                Name = "Name 1",
                CreatedAt = DateTime.MinValue,
                UpdatedAt = DateTime.MinValue,
            },
            new Document
            {
                Id = Guid.Parse("3922640e-9046-4b45-be7e-7bd3309ea2c8"),
                TemplateId = Guid.Parse("6268b415-181a-4e35-8548-128299c21d67"),
                UserId = Guid.Parse("badf6df6-3bbc-4255-ab62-5d0359547839"),
                Name = "Name 2",
                CreatedAt = DateTime.MinValue,
                UpdatedAt = DateTime.MinValue,
            },
        ];
    }

    private static Mapper CreateMapperProfile()
    {
        var myProfile = new AutoMapperProfile();
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile(myProfile));

        return new Mapper(configuration);
    }

}
