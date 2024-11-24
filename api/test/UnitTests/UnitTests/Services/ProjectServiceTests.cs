using Homemap.ApplicationCore.Services;
using AutoMapper;
using Moq;
using Homemap.ApplicationCore.Interfaces.Repositories;
using Homemap.Domain.Core;
using Homemap.ApplicationCore.Models;

namespace ApplicationCoreTests.Services;
[TestClass]
public class ProjectServiceTests
{
    private Mock<IMapper> _mapperMock;
    private Mock<ICrudRepository<Project>> _repositoryMock;
    private ProjectService _service;

    [TestInitialize]
    public void SetUp() {
        _mapperMock = new Mock<IMapper>();
        _repositoryMock = new Mock<ICrudRepository<Project>>();
        _service = new ProjectService(_mapperMock.Object, _repositoryMock.Object);
    }

    [TestMethod]
    public async Task Test_CreateAsync() {
        // Arrange
        var inputDto = new ProjectDto { Name = "project 34" };
        var mappedEntity = new Project { Name = "project 34" };
        var savedEntity = new Project {
            Id = 1,
            Name = "project 34",
            CreatedAt = DateTime.UtcNow,
            LastModifiedAt = DateTime.UtcNow
        };
        var expectedDto = new ProjectDto {
            Id = savedEntity.Id,
            Name = savedEntity.Name,
            CreatedAt = savedEntity.CreatedAt,
            LastModifiedAt = savedEntity.LastModifiedAt
        };

        _mapperMock.Setup(m => m.Map<Project>(inputDto)).Returns(mappedEntity);
        _mapperMock.Setup(m => m.Map<ProjectDto>(savedEntity)).Returns(expectedDto);
        _repositoryMock.Setup(r => r.AddAsync(mappedEntity)).ReturnsAsync(savedEntity);
        _repositoryMock.Setup(r => r.SaveAsync()).ReturnsAsync(true);

        // Act
        var result = await _service.CreateAsync(inputDto);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(expectedDto.Id, result.Id);
        Assert.AreEqual(expectedDto.Name, result.Name);
        Assert.AreEqual(expectedDto.CreatedAt, result.CreatedAt);
        Assert.AreEqual(expectedDto.LastModifiedAt, result.LastModifiedAt);

        // Verify
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Project>()), Times.Once());
        _repositoryMock.Verify(r => r.SaveAsync(), Times.Once());
    }
    [TestMethod]
    public async Task Test_GetAllAsync() {
        // Arrange
        var projects = new List<Project>
        {
            new Project { Id = 1, Name = "project 1", CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow },
            new Project { Id = 2, Name = "project 2", CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow }
        };

        var expectedProjectsDtos = new List<ProjectDto>
        {
            new ProjectDto { Id = 1, Name = "project 1", CreatedAt = projects[0].CreatedAt, LastModifiedAt = projects[0].LastModifiedAt },
            new ProjectDto { Id = 2, Name = "project 2", CreatedAt = projects[1].CreatedAt, LastModifiedAt = projects[1].LastModifiedAt }
        };

        _repositoryMock.Setup(r => r.FindAllAsync()).ReturnsAsync(projects);
        _mapperMock.Setup(m => m.Map<IReadOnlyList<ProjectDto>>(projects)).Returns(expectedProjectsDtos);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(expectedProjectsDtos.Count, result.Count);

        for (int i = 0; i < expectedProjectsDtos.Count; i++) {
            Assert.AreEqual(expectedProjectsDtos[i].Id, result[i].Id);
            Assert.AreEqual(expectedProjectsDtos[i].Name, result[i].Name);
            Assert.AreEqual(expectedProjectsDtos[i].CreatedAt, result[i].CreatedAt);
            Assert.AreEqual(expectedProjectsDtos[i].LastModifiedAt, result[i].LastModifiedAt);
        }
        // Verify
        _repositoryMock.Verify(r => r.FindAllAsync(), Times.Once());
    }
}