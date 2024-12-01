using FluentValidation;
using Homemap.ApplicationCore.Interfaces.Services;
using Homemap.ApplicationCore.Models;
using Homemap.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ErrorOr;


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
    public async Task GetById_ReturnsNotFound_WhenProjectNotFound() {
        // Arrange
        _serviceMock
        .Setup(s => s.GetByIdAsync(It.IsAny<int>()))
        .ReturnsAsync(ErrorOr<ProjectDto>.From(new List<Error>
        {
            Error.NotFound("Project not found")
        }))
        .Verifiable();

        var actionResult = await _controller.GetById(999);

        Assert.IsNotNull(actionResult);
        Assert.IsInstanceOfType(actionResult.Result, typeof(NotFoundResult));
    }
    [TestMethod]
    public async Task GetById_ReturnsOkResult_WhenProjectExists() {
        // Arrange
        int projectId = 1;
        var expectedProject = new ProjectDto {
            Id = projectId,
            Name = "Project 1",
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            LastModifiedAt = DateTime.UtcNow.AddHours(-3)
        };

        // Mock the service to return a successful ErrorOr containing the ProjectDto
        _serviceMock
        .Setup(s => s.GetByIdAsync(It.IsAny<int>()))
        .ReturnsAsync(expectedProject);

        // Act
        var actionResult = await _controller.GetById(projectId);

        // Assert
        Assert.IsNotNull(actionResult);
        var okResult = actionResult.Result as OkObjectResult;
        Assert.IsNotNull(okResult, "Expected result to be of type OkObjectResult.");

    }
}
