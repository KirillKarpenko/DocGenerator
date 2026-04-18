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

public class TemplateServiceTests
{
    [Test]
    public async Task TemplateServiceGetAllReturnsTestModels()
    {
        // Arrange
        var expected = GetTestTemplatesModels().ToList();
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork
            .Setup(m => m.TemplateRepository.GetFilteredAsync(f => true))
            .ReturnsAsync(GetTestTemplatesEntities().AsQueryable);
        ITemplateService templateService = new TemplateService(mockUnitOfWork.Object, CreateMapperProfile());

        //Act
        var actual = (await templateService.GetAllAsync()).ToList();

        //Assert
        for (int i = 0; i < actual.Count; i++)
        {
            Assert.That(actual[i].Id, Is.EqualTo(expected[i].Id));
        }
    }


    [Test]
    public async Task TemplateServiceGetByIdAsyncReturnsTestModel()
    {
        // Arrange
        var expected = GetTestTemplatesModels().First();
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork
            .Setup(m => m.TemplateRepository.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(GetTestTemplatesEntities().First);
        ITemplateService bookService = new TemplateService(mockUnitOfWork.Object, CreateMapperProfile());

        //Act
        var actual = await bookService.GetByIdAsync(Guid.Parse("84d29559-4c0c-4fd0-8d86-403347401f4c"));

        //Assert
        Assert.That(actual.Id, Is.EqualTo(expected.Id));
    }

    [Test]
    public void TemplateServiceGetByIdAsyncThrowsNotFoundExceptionWhenTemplateNotFound()
    {
        // Arrange
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork.Setup(x => x.TemplateRepository.GetByIdAsync(It.IsAny<Guid>()));
        ITemplateService bookService = new TemplateService(mockUnitOfWork.Object, CreateMapperProfile());

        // Assert
        _ = Assert.ThrowsAsync<NotFoundException>(() => bookService.GetByIdAsync(Guid.Parse("13e47e88-f63c-4e26-b7db-b9594b5c4e9e")));
    }

    [Test]
    public async Task TemplateServiceAddAsyncAddsModel()
    {
        //Arrange
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork.Setup(x => x.TemplateRepository.AddAsync(It.IsAny<Template>()));
        ITemplateService templateService = new TemplateService(mockUnitOfWork.Object, CreateMapperProfile());
        var template = new TemplateCreateRequest
        {
            Title = "NewTemplate",
            Content = "NewContent",
        };

        //Act
        await templateService.AddAsync(template);

        //Assert
        mockUnitOfWork.Verify(x => x.TemplateRepository.AddAsync(It.Is<Template>(b => b.Title == template.Title && b.Content == template.Content)), Times.Once);
        mockUnitOfWork.Verify(x => x.SaveAsync(), Times.Once);
    }

    [Test]
    public void TemplateServiceAddAsyncThrowsServiceExceptionWithEmptyTitle()
    {
        // Arrange
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork.Setup(x => x.TemplateRepository.AddAsync(It.IsAny<Template>()));
        ITemplateService bookService = new TemplateService(mockUnitOfWork.Object, CreateMapperProfile());
        var template = new TemplateCreateRequest
        {
            Title = "",
            Content = "NewContent",
        };

        // Assert
        _ = Assert.ThrowsAsync<ServiceException>(() => bookService.AddAsync(template));
    }

    [TestCase("84d29559-4c0c-4fd0-8d86-403347401f4c")]
    [TestCase("3922640e-9046-4b45-be7e-7bd3309ea2c8")]
    public async Task TemplateServiceDeleteByIdAsyncDeletesTemplate(string templateId)
    {
        //Arrange
        var template = GetTestTemplatesModels().First(x => x.Id == Guid.Parse(templateId));
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork
            .Setup(m => m.TemplateRepository.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(GetTestTemplatesEntities().First);
        _ = mockUnitOfWork.Setup(x => x.TemplateRepository.DeleteByIdAsync(It.IsAny<Guid>()));
        ITemplateService templateService = new TemplateService(mockUnitOfWork.Object, CreateMapperProfile());

        //Act
        await templateService.DeleteByIdAsync(Guid.Parse(templateId));

        //Assert
        mockUnitOfWork.Verify(x => x.TemplateRepository.DeleteByIdAsync(Guid.Parse(templateId)), Times.Once);
        mockUnitOfWork.Verify(x => x.SaveAsync(), Times.Once);
    }

    [Test]
    public async Task TemplateServiceUpdateAsyncUpdatesTemplate()
    {
        //Arrange
        var template = new TemplateUpdateRequest
        {
            Id = Guid.Parse("84d29559-4c0c-4fd0-8d86-403347401f4c"),
            Title = "ChangedTitle",
            Content = "ChangedContent",
        };
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork
            .Setup(m => m.TemplateRepository.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync(GetTestTemplatesEntities().First);
        _ = mockUnitOfWork.Setup(x => x.TemplateRepository.UpdateAsync(It.IsAny<Template>()));
        ITemplateService templateService = new TemplateService(mockUnitOfWork.Object, CreateMapperProfile());

        //Act
        await templateService.UpdateAsync(template);

        //Assert
        mockUnitOfWork.Verify(x => x.TemplateRepository.UpdateAsync(It.Is<Template>(b => b.Title == template.Title && b.Content == template.Content)), Times.Once);

        mockUnitOfWork.Verify(x => x.SaveAsync(), Times.Once);
    }

    [Test]
    public void TemplateServiceUpdateAsyncThrowsNotFoundExceptionWhenTemplateNotFound()
    {
        // Arrange
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork.Setup(x => x.TemplateRepository.UpdateAsync(It.IsAny<Template>()));
        ITemplateService bookService = new TemplateService(mockUnitOfWork.Object, CreateMapperProfile());
        var template = new TemplateUpdateRequest
        {
            Id = Guid.Parse("13e47e88-f63c-4e26-b7db-b9594b5c4e9e"),
            Title = "ChangedTitle",
            Content = "ChangedContent",
        };

        // Assert
        _ = Assert.ThrowsAsync<NotFoundException>(() => bookService.UpdateAsync(template));
    }

    [Test]
    public void TemplateServiceUpdateAsyncThrowsServiceExceptionWithEmptyTitle()
    {
        // Arrange
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork.Setup(x => x.TemplateRepository.UpdateAsync(It.IsAny<Template>()));
        ITemplateService bookService = new TemplateService(mockUnitOfWork.Object, CreateMapperProfile());
        var template = new TemplateUpdateRequest
        {
            Id = Guid.Parse("84d29559-4c0c-4fd0-8d86-403347401f4c"),
            Title = "",
            Content = "ChangedContent",
        };

        // Assert
        _ = Assert.ThrowsAsync<ServiceException>(() => bookService.UpdateAsync(template));
    }

    [Test]
    public void TemplateServiceUpdateAsyncThrowsServiceExceptionWithEmptyContent()
    {
        // Arrange
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        _ = mockUnitOfWork.Setup(x => x.TemplateRepository.UpdateAsync(It.IsAny<Template>()));
        ITemplateService bookService = new TemplateService(mockUnitOfWork.Object, CreateMapperProfile());
        var template = new TemplateUpdateRequest
        {
            Id = Guid.Parse("84d29559-4c0c-4fd0-8d86-403347401f4c"),
            Title = "ChangedTitle",
            Content = "",
        };

        // Assert
        _ = Assert.ThrowsAsync<ServiceException>(() => bookService.UpdateAsync(template));
    }

    private IEnumerable<TemplateDto> GetTestTemplatesModels()
    {
        return
        [
            new TemplateDto
            {
                Id = Guid.Parse("84d29559-4c0c-4fd0-8d86-403347401f4c"),
                Title = "Template 1",
                Content = "Content 1",
                CreatedAt = DateTime.MinValue,
            },
            new TemplateDto
            {
                Id = Guid.Parse("3922640e-9046-4b45-be7e-7bd3309ea2c8"),
                Title = "Template 2",
                Content = "Content 2",
                CreatedAt = DateTime.MinValue,
            },
        ];
    }


    private List<Template> GetTestTemplatesEntities()
    {
        return
        [
            new Template
            {
                Id = Guid.Parse("84d29559-4c0c-4fd0-8d86-403347401f4c"),
                Title = "Template 1",
                Content = "Content 1",
                CreatedAt = DateTime.MinValue,
                UpdatedAt = DateTime.MinValue,
            },
            new Template
            {
                Id = Guid.Parse("3922640e-9046-4b45-be7e-7bd3309ea2c8"),
                Title = "Template 2",
                Content = "Content 2",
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
