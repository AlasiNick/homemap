using Homemap.ApplicationCore.Services;
using AutoMapper;
using Moq;
using Homemap.ApplicationCore.Interfaces.Repositories;
using Homemap.Domain.Core;
using Homemap.ApplicationCore.Models;
using Homemap.ApplicationCore.Errors;

namespace ApplicationCoreTests.Services;

[TestClass]
public class ProjectServiceTests {
    private Mock<IMapper> _mapperMock;
    private Mock<ICrudRepository<Project>> _repositoryMock;
    private ProjectService _service;

    public ProjectServiceTests() {
    _mapperMock = new Mock<IMapper>();
    _repositoryMock = new Mock<ICrudRepository<Project>>();
    _service = new ProjectService(_mapperMock.Object, _repositoryMock.Object);
    }

    [TestMethod]
    public async Task Test_CreateAsync_ReturnProjectDto() {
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
    public async Task Test_GetAllAsync_ReturnListOfProjectDtos() {
        var projects = new List<Project>
        {
            new Project { Id = 1, Name = "project 1", CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow },
            new Project { Id = 2, Name = "project 2", CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow }
        };

        var projectsDtos = new List<ProjectDto>
        {
            new ProjectDto { Id = 1, Name = "project 1", CreatedAt = projects[0].CreatedAt, LastModifiedAt = projects[0].LastModifiedAt },
            new ProjectDto { Id = 2, Name = "project 2", CreatedAt = projects[1].CreatedAt, LastModifiedAt = projects[1].LastModifiedAt }
        };

        _repositoryMock.Setup(r => r.FindAllAsync()).ReturnsAsync(projects);
        _mapperMock.Setup(m => m.Map<IReadOnlyList<ProjectDto>>(projects)).Returns(projectsDtos);

        var result = await _service.GetAllAsync();

        Assert.IsNotNull(result);
        Assert.AreEqual(projectsDtos.Count, result.Count);
        for (int i = 0; i < projectsDtos.Count; i++) {
            Assert.AreEqual(projectsDtos[i].Id, result[i].Id);
            Assert.AreEqual(projectsDtos[i].Name, result[i].Name);
            Assert.AreEqual(projectsDtos[i].CreatedAt, result[i].CreatedAt);
            Assert.AreEqual(projectsDtos[i].LastModifiedAt, result[i].LastModifiedAt);
        }

        _repositoryMock?.Verify(r => r.FindAllAsync(), Times.Once());
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    public async Task Test_GetByIdAsync_EntityDoesNotExist(int projectId) {
        _repositoryMock.Setup(r => r.FindByIdAsync(projectId)).ReturnsAsync(null as Project);

        var result = await _service.GetByIdAsync(projectId);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.EntityNotFound($"Project was not found ('{projectId}')").Code, result.FirstError.Code);

        _repositoryMock.Verify(r => r.FindByIdAsync(projectId), Times.Once());
    }

    [TestMethod]
    [DataRow(1, "project 1")]
    [DataRow(2, "project 2")]
    public async Task Test_GetByIdAsync_EntityExists(int projectId, string projectName) {

        var project = new Project {
            Id = projectId,
            Name = projectName,
            CreatedAt = DateTime.UtcNow,
            LastModifiedAt = DateTime.UtcNow
        };
        var projectDto = new ProjectDto {
            Id = project.Id,
            Name = project.Name,
            CreatedAt = project.CreatedAt,
            LastModifiedAt = project.LastModifiedAt
        };

        _repositoryMock.Setup(r => r.FindByIdAsync(projectId)).ReturnsAsync(project);
        _mapperMock.Setup(m => m.Map<ProjectDto>(project)).Returns(projectDto);

        var result = await _service.GetByIdAsync(projectId);

        Assert.IsNotNull(result);
        Assert.AreEqual(projectDto.Id, result.Value.Id);
        Assert.AreEqual(projectDto.Name, result.Value.Name);
        Assert.AreEqual(projectDto.CreatedAt, result.Value.CreatedAt);
        Assert.AreEqual(projectDto.LastModifiedAt, result.Value.LastModifiedAt);

        _repositoryMock.Verify(r => r.FindByIdAsync(projectId), Times.Once());
    }

    [TestMethod]
    public async Task Test_UpdateAsync_EntityExists() {
        int id = 1;
        var projectDto = new ProjectDto {
            Name = "project 323",
        };
        var project = new Project {
            Id = 1,
            Name = "old name",
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            LastModifiedAt = DateTime.UtcNow.AddDays(-1)
        };
        var savedProject = new Project {
            Id = 1,
            Name = "project 34",
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            LastModifiedAt = DateTime.UtcNow
        };
        var expectedDto = new ProjectDto {
            Id = 1,
            Name = "project 323",
            CreatedAt = savedProject.CreatedAt,
            LastModifiedAt = savedProject.LastModifiedAt
        };


        _repositoryMock.Setup(r => r.FindByIdAsync(id)).ReturnsAsync(project);
        _mapperMock.Setup(m => m.Map<Project>(projectDto)).Returns(savedProject);
        _repositoryMock.Setup(r => r.SaveAsync()).ReturnsAsync(true);
        _mapperMock.Setup(m => m.Map<ProjectDto>(project)).Returns(projectDto);

        var result = await _service.UpdateAsync(id,projectDto);

        Assert.IsNotNull(result);
        Assert.AreEqual(expectedDto.Id, result.Value.Id);
        Assert.AreEqual(expectedDto.Name, result.Value.Name);
        Assert.AreEqual(expectedDto.CreatedAt, result.Value.CreatedAt);
        Assert.AreEqual(expectedDto.LastModifiedAt, result.Value.LastModifiedAt);
    }
}