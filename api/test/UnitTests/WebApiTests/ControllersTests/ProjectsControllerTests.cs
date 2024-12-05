using FluentValidation;
using Homemap.ApplicationCore.Interfaces.Services;
using Homemap.ApplicationCore.Models;
using Homemap.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ErrorOr;
using System.ComponentModel.DataAnnotations;
using FluentValidation.Results;
using Homemap.ApplicationCore.Errors;
using Microsoft.CodeAnalysis;


namespace WebAPITests.ControllersTests;

[TestClass]
public class ProjectsControllerTests{

    private Mock<IService<ProjectDto>> _serviceMock;
    private Mock<IValidator<ProjectDto>> _validatorMock;
    private ProjectsController _controller;

    public ProjectsControllerTests() {
        _serviceMock = new Mock<IService<ProjectDto>>();
        _validatorMock = new Mock<IValidator<ProjectDto>>();
        _controller = new ProjectsController(_serviceMock.Object, _validatorMock.Object);
    }
    /*Took a look on Microsoft documentation, but it was for XUnit tests, so I 
     googled alternative for MSTest framework*/
    [TestMethod]
    public async Task Test_GetAllAsync_ReturnsOkResultWithProjects() {

        var projects = new List<ProjectDto> { new ProjectDto { Id = 1, Name = "Project 1",
            CreatedAt = DateTime.Now.AddDays(-1), LastModifiedAt = DateTime.Now.AddHours(-3) } };
        _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(projects);

        var result = await _controller.GetAll();

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult.StatusCode);
        var returnedProjects = okResult.Value as IReadOnlyList<ProjectDto>;
        Assert.IsNotNull(returnedProjects);
        Assert.AreEqual(1, returnedProjects.Count);

        _serviceMock.Verify(s => s.GetAllAsync(), Times.Once());
    }


    [TestMethod]
    public async Task Test_GetById_ReturnsNotFound() {
        _serviceMock
        .Setup(s => s.GetByIdAsync(It.IsAny<int>()))
        .ReturnsAsync(ErrorOr<ProjectDto>.From(new List<Error>
        {
            Error.NotFound("Project not found")
        }));

        var actionResult = await _controller.GetById(999);

        Assert.IsNotNull(actionResult);
        Assert.IsInstanceOfType(actionResult.Result, typeof(NotFoundResult));
        _serviceMock.Verify(s => s.GetByIdAsync(It.IsAny<int>()), Times.Once());
    }
    [TestMethod]
    public async Task Test_GetById_ReturnsOkResult() {
        int projectId = 1;
        var expectedProject = new ProjectDto {
            Id = projectId,
            Name = "Project 1",
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            LastModifiedAt = DateTime.UtcNow.AddHours(-3)
        };

        _serviceMock
        .Setup(s => s.GetByIdAsync(projectId))
        .ReturnsAsync(expectedProject);

        var actionResult = await _controller.GetById(projectId);

        Assert.IsNotNull(actionResult);
        Assert.IsNotNull(actionResult.Value);
        Assert.AreEqual(expectedProject.Id, actionResult.Value.Id);
        Assert.AreEqual(expectedProject.Name, actionResult.Value.Name);
        Assert.AreEqual(expectedProject.CreatedAt, actionResult.Value.CreatedAt);
        Assert.AreEqual(expectedProject.LastModifiedAt, actionResult.Value.LastModifiedAt);

        _serviceMock.Verify(s => s.GetByIdAsync(projectId), Times.Once());

    }

    [TestMethod]
    public async Task Test_Create_ReturnsCreated() {
        var newProject = new ProjectDto { Name = "New Project" };
        _validatorMock.Setup(v => v.ValidateAsync(newProject, default))
              .ReturnsAsync(new FluentValidation.Results.ValidationResult(new List<ValidationFailure>()));

        _serviceMock.Setup(s => s.CreateAsync(newProject))
                    .ReturnsAsync(newProject);

        var result = await _controller.Create(newProject);

        var createdAtActionResult = result.Result as CreatedAtActionResult;
        Assert.IsNotNull(createdAtActionResult);
        Assert.AreEqual(201, createdAtActionResult.StatusCode);

        _serviceMock.Verify(s => s.CreateAsync(newProject), Times.Once);
    }

    [TestMethod]
    public async Task Test_Create_ReturnsBadRequest() {
        var invalidProject = new ProjectDto { Name = "" };
        var validationFailure = new List<ValidationFailure> { new ValidationFailure("Name", "Name is required") };

        _validatorMock.Setup(v => v.ValidateAsync(invalidProject, default))
                      .ReturnsAsync(new FluentValidation.Results.ValidationResult(validationFailure));

        var result = await _controller.Create(invalidProject);

        var badRequestResult = result.Result as BadRequestObjectResult;
        Assert.IsNotNull(badRequestResult);
        Assert.AreEqual(400, badRequestResult.StatusCode);
    }

    [TestMethod]
    public async Task Test_Update_ReturnsBadRequest() {
        var invalidProject = new ProjectDto { Name = "" }; 
        var validationFailure = new List<ValidationFailure> { new ValidationFailure("Name", "Name is required") };

        _validatorMock.Setup(v => v.ValidateAsync(invalidProject, default))
                      .ReturnsAsync(new FluentValidation.Results.ValidationResult(validationFailure));

        _serviceMock.Setup(s => s.UpdateAsync(It.IsAny<int>(), It.IsAny<ProjectDto>())).ReturnsAsync(null as ProjectDto);

        var result = await _controller.Update(1, invalidProject);

        var badRequestResult = result.Result as BadRequestObjectResult;
        Assert.IsNotNull(badRequestResult);
        Assert.AreEqual(400, badRequestResult.StatusCode);
    }

    [TestMethod]
    public async Task Test_Update_ReturnsNotFound() {
        var validProject = new ProjectDto { Id = 1, Name = "Updated Project" };
        _validatorMock.Setup(v => v.ValidateAsync(validProject, default))
                      .ReturnsAsync(new FluentValidation.Results.ValidationResult());

        _serviceMock.Setup(s => s.UpdateAsync(It.IsAny<int>(), validProject)).ReturnsAsync(ErrorOr<ProjectDto>.From(new List<Error>
        {
            Error.NotFound("Project not found")
        }));

        var result = await _controller.Update(1, validProject);

        var notFoundResult = result.Result as NotFoundResult;
        Assert.IsNotNull(notFoundResult);
        Assert.AreEqual(404, notFoundResult.StatusCode);

        _serviceMock.Verify(s => s.UpdateAsync(It.IsAny<int>(), validProject), Times.Once);
    }

    [TestMethod]
    public async Task Test_Update_ReturnsProjectDto() {
        var validProject = new ProjectDto {
            Id = 1,
            Name = "Updated Project",
            CreatedAt = DateTime.UtcNow.AddDays(-2),
            LastModifiedAt = DateTime.UtcNow
        };

        _validatorMock.Setup(v => v.ValidateAsync(validProject, default))
                      .ReturnsAsync(new FluentValidation.Results.ValidationResult());
        _serviceMock.Setup(s => s.UpdateAsync(1, validProject))
                    .ReturnsAsync(validProject); 

        var result = await _controller.Update(1, validProject);

        var returnedProject = result.Value as ProjectDto;
        Assert.IsNotNull(returnedProject);
        Assert.AreEqual(validProject.Id, returnedProject.Id);
        Assert.AreEqual(validProject.Name, returnedProject.Name);
        Assert.AreEqual(validProject.CreatedAt, returnedProject.CreatedAt);
        Assert.AreEqual(validProject.LastModifiedAt, returnedProject.LastModifiedAt);

        _serviceMock.Verify(s => s.UpdateAsync(1, validProject), Times.Once);
    }

    [TestMethod]
    public async Task Test_Delete_ReturnsNoContent() {
        var projectId = 1;
        _serviceMock.Setup(s => s.DeleteAsync(projectId))
            .ReturnsAsync(Result.Deleted);

        var result = await _controller.Delete(projectId);

        var noContentResult = result as NoContentResult;
        Assert.IsNotNull(noContentResult);
        Assert.AreEqual(204, noContentResult.StatusCode);

        _serviceMock.Verify(s => s.DeleteAsync(projectId), Times.Once);
    }

    [TestMethod]
    public async Task Test_Delete_ReturnsNotFound() {
        _serviceMock
       .Setup(s => s.DeleteAsync(It.IsAny<int>()))
       .ReturnsAsync(ErrorOr<Deleted>.From(new List<Error>
       {
            Error.NotFound("Project not found")
       }));

        var actionResult = await _controller.Delete(999);

        Assert.IsNotNull(actionResult);
        Assert.IsInstanceOfType(actionResult, typeof(NotFoundResult));
        _serviceMock.Verify(s => s.DeleteAsync(It.IsAny<int>()), Times.Once);
    }
}
