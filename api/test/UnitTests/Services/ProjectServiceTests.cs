using Homemap.ApplicationCore.Services;
using AutoMapper;
using Moq;
using Homemap.ApplicationCore.Interfaces.Repositories;
using Homemap.Domain.Core;
using Homemap.ApplicationCore.Models;
using Homemap.ApplicationCore.Errors;
using ErrorOr;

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

    private void AssertProjectDtoEquality(ProjectDto expected, ProjectDto actual) {
        Assert.AreEqual(expected.Id, actual.Id);
        Assert.AreEqual(expected.Name, actual.Name);
        Assert.AreEqual(expected.CreatedAt, actual.CreatedAt);
        Assert.AreEqual(expected.LastModifiedAt, actual.LastModifiedAt);
    }

    [TestMethod]
    public async Task Test_CreateAsync_ReturnProjectDto() {
        // Arrange
        var inputProjectDto = new ProjectDto { Name = "project 34" };
        var mappedProject = new Project { Name = "project 34" };
        var savedProject = new Project {
            Id = 1,
            Name = "project 34",
            CreatedAt = DateTime.UtcNow,
            LastModifiedAt = DateTime.UtcNow
        };
        var expectedDto = new ProjectDto {
            Id = savedProject.Id,
            Name = savedProject.Name,
            CreatedAt = savedProject.CreatedAt,
            LastModifiedAt = savedProject.LastModifiedAt
        };

        _mapperMock.Setup(m => m.Map<Project>(inputProjectDto)).Returns(mappedProject);
        _mapperMock.Setup(m => m.Map<ProjectDto>(savedProject)).Returns(expectedDto);
        _repositoryMock.Setup(r => r.AddAsync(mappedProject)).ReturnsAsync(savedProject);
        _repositoryMock.Setup(r => r.SaveAsync()).ReturnsAsync(true);

        // Act
        var result = await _service.CreateAsync(inputProjectDto);

        // Assert
        AssertProjectDtoEquality(expectedDto, result);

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
            AssertProjectDtoEquality(projectsDtos[i], result[i]);
        }

        _repositoryMock.Verify(r => r.FindAllAsync(), Times.Once());
    }

    [TestMethod]
    public async Task Test_GetByIdAsync_EntityDoesNotExist() {
        int projectId = 3;
        _repositoryMock.Setup(r => r.FindByIdAsync(projectId)).ReturnsAsync(null as Project);

        var result = await _service.GetByIdAsync(projectId);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.EntityNotFound($"Project was not found ('{projectId}')").Code, result.FirstError.Code);

        _repositoryMock.Verify(r => r.FindByIdAsync(projectId), Times.Once());
    }

    [TestMethod]
    [DataRow(1, "project 1")]
    [DataRow(2, "project 2")]
    public async Task Test_GetByIdAsync_ReturnProjectDto(int projectId, string projectName) {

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
        AssertProjectDtoEquality(projectDto, result.Value);

        _repositoryMock.Verify(r => r.FindByIdAsync(projectId), Times.Once());
    }

    [TestMethod]
    [DataRow(1, "Updated Project 1")]
    [DataRow(2, "Another Updated Project 2")]
    public async Task Test_UpdateAsync_ReturnUpdatedProjectDto(int projectId, string updatedName) {
        var projectDto = new ProjectDto { Id = projectId, Name = updatedName };
        var project = new Project {
            Id = projectId,
            Name = "Original Project",
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            LastModifiedAt = DateTime.UtcNow.AddDays(-1)
        };
        var updatedProject = new Project {
            Id = projectId,
            Name = updatedName,
            CreatedAt = project.CreatedAt,
            LastModifiedAt = DateTime.UtcNow
        };
        var expectedProjectDto = new ProjectDto {
            Id = updatedProject.Id,
            Name = updatedProject.Name,
            CreatedAt = updatedProject.CreatedAt,
            LastModifiedAt = updatedProject.LastModifiedAt
        };

        _repositoryMock.Setup(r => r.FindByIdAsync(projectId)).ReturnsAsync(project);
        _mapperMock.Setup(m => m.Map(projectDto, project)).Returns(updatedProject);
        _mapperMock.Setup(m => m.Map<ProjectDto>(updatedProject)).Returns(expectedProjectDto);
        _repositoryMock.Setup(r => r.SaveAsync()).ReturnsAsync(true);

        var result = await _service.UpdateAsync(projectId, projectDto);

        Assert.IsNotNull(result);
        Assert.IsFalse(result.IsError);
        AssertProjectDtoEquality(expectedProjectDto, result.Value);

        _repositoryMock.Verify(r => r.FindByIdAsync(projectId), Times.Once());
        _repositoryMock.Verify(r => r.Update(It.IsAny<Project>()), Times.Once());
        _repositoryMock.Verify(r => r.SaveAsync(), Times.Once());
    }

    [TestMethod]
    public async Task Test_UpdateAsync_EntityDoesNotExist() {
        int projectId = 3;
        string updatedName = "Not a real Project";

        var dto = new ProjectDto { Id = projectId, Name = updatedName };

        _repositoryMock.Setup(r => r.FindByIdAsync(projectId)).ReturnsAsync(null as Project);

        var result = await _service.UpdateAsync(projectId, dto);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.EntityNotFound($"Project was not found ('{projectId}')").Code, result.FirstError.Code);

        _repositoryMock.Verify(r => r.FindByIdAsync(projectId), Times.Once());
    }

    [TestMethod]
    public async Task Test_UpdateAsync_ReturnIllegalOperationError() {
        int projectId = 1;
        var projectDto = new ProjectDto { Id = 2, Name = "Updated Project" };
        var project = new Project {
            Id = projectId,
            Name = "Original Project",
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            LastModifiedAt = DateTime.UtcNow.AddDays(-1)
        };

        _repositoryMock.Setup(r => r.FindByIdAsync(projectId)).ReturnsAsync(project);

        var result = await _service.UpdateAsync(projectId, projectDto);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.IllegalOperation($"You are not allowed to modify Project id").Code, result.FirstError.Code);

        _repositoryMock.Verify(r => r.FindByIdAsync(projectId), Times.Once());
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(89)]
    public async Task Test_DeleteAsync_ReturnDeleted(int projectId) {
        var project = new Project {
            Id = projectId,
            Name = "Project to Delete",
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            LastModifiedAt = DateTime.UtcNow.AddDays(-1)
        };

        _repositoryMock.Setup(r => r.FindByIdAsync(projectId)).ReturnsAsync(project);
        _repositoryMock.Setup(r => r.SaveAsync()).ReturnsAsync(true);

        var result = await _service.DeleteAsync(projectId);

        Assert.IsNotNull(result);
        Assert.AreEqual(Result.Deleted, result.Value);

        _repositoryMock.Verify(r => r.FindByIdAsync(projectId), Times.Once());
        _repositoryMock.Verify(r => r.Remove(project), Times.Once());
        _repositoryMock.Verify(r => r.SaveAsync(), Times.Once());
    }

    [TestMethod]
    public async Task Test_DeleteAsync_EntityDoesNotExist() {
        int projectId = 3;
        _repositoryMock.Setup(r => r.FindByIdAsync(projectId)).ReturnsAsync(null as Project);

        var result = await _service.DeleteAsync(projectId);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.EntityNotFound($"Project was not found ('{projectId}')").Code, result.FirstError.Code);

        _repositoryMock.Verify(r => r.FindByIdAsync(projectId), Times.Once());
    }
}