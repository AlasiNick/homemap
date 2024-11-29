using FluentValidation;
using Homemap.ApplicationCore.Interfaces.Services;
using Homemap.ApplicationCore.Models;
using Homemap.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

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

    [TestMethod]
    public async Task Test_GetAllAsync_ReturnsOkResultWithProjects() {

        var projects = new List<ProjectDto> { new ProjectDto { Id = 1, Name = "Project 1" } };
        _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(projects);

        var result = await _controller.GetAll();

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult.StatusCode);
        var returnedProjects = okResult.Value as IReadOnlyList<ProjectDto>;
        Assert.IsNotNull(returnedProjects);
        Assert.AreEqual(1, returnedProjects.Count);
    }

}
