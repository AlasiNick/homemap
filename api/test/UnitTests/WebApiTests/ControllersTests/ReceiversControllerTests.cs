using ErrorOr;
using FluentValidation.Results;
using FluentValidation;
using Homemap.ApplicationCore.Interfaces.Services;
using Homemap.ApplicationCore.Models;
using Homemap.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace WebAPITests.ControllersTests;
[TestClass]
public class ReceiversControllerTests {
    private Mock<IReceiverService> _serviceMock;
    private Mock<IValidator<ReceiverDto>> _validatorMock;
    private ReceiversController _controller;

    public ReceiversControllerTests() {
        _serviceMock = new Mock<IReceiverService>();
        _validatorMock = new Mock<IValidator<ReceiverDto>>();
        _controller = new ReceiversController(_serviceMock.Object, _validatorMock.Object);
    }

    [TestMethod]
    public async Task Test_GetAllByProject_ReturnsOkResultWithReceivers() {
        var receivers = new List<ReceiverDto> { new ReceiverDto { Id = 1, Name = "Receiver 1", CreatedAt = DateTime.UtcNow.AddDays(-1), LastModifiedAt = DateTime.UtcNow.AddHours(-3) } };
        _serviceMock.Setup(s => s.GetAllAsync(It.IsAny<int>())).ReturnsAsync(receivers);

        var result = await _controller.GetAllByProject(1);

        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult.StatusCode);
        var returnedReceivers = okResult.Value as IReadOnlyList<ReceiverDto>;
        Assert.IsNotNull(returnedReceivers);
        Assert.AreEqual(1, returnedReceivers.Count);
        Assert.AreEqual(receivers[0].CreatedAt, returnedReceivers[0].CreatedAt);
        Assert.AreEqual(receivers[0].LastModifiedAt, returnedReceivers[0].LastModifiedAt);

        _serviceMock.Verify(s => s.GetAllAsync(It.IsAny<int>()), Times.Once);
    }

    [TestMethod]
    public async Task Test_GetById_ReturnsNotFound() {
        _serviceMock.Setup(s => s.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(ErrorOr<ReceiverDto>.From(new List<Error> { Error.NotFound("Receiver not found") }));

        var result = await _controller.GetById(999);

        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        _serviceMock.Verify(s => s.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [TestMethod]
    public async Task Test_GetById_ReturnsOkResult() {
        int receiverId = 1;
        var expectedReceiver = new ReceiverDto { Id = receiverId, Name = "Receiver 1", CreatedAt = DateTime.UtcNow.AddDays(-1), LastModifiedAt = DateTime.UtcNow.AddHours(-3) };

        _serviceMock.Setup(s => s.GetByIdAsync(receiverId)).ReturnsAsync(expectedReceiver);

        var result = await _controller.GetById(receiverId);

        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(expectedReceiver.Id, result.Value.Id);
        Assert.AreEqual(expectedReceiver.Name, result.Value.Name);
        Assert.AreEqual(expectedReceiver.CreatedAt, result.Value.CreatedAt);
        Assert.AreEqual(expectedReceiver.LastModifiedAt, result.Value.LastModifiedAt);

        _serviceMock.Verify(s => s.GetByIdAsync(receiverId), Times.Once);
    }

    public async Task Test_CreateReceiver_ReturnsCreated() {
        var newReceiver = new ReceiverDto { Name = "New Receiver" };
        _validatorMock.Setup(v => v.ValidateAsync(newReceiver, default)).ReturnsAsync(new FluentValidation.Results.ValidationResult());
        _serviceMock.Setup(s => s.CreateAsync(It.IsAny<int>(), newReceiver)).ReturnsAsync(newReceiver);

        var result = await _controller.CreateReceiver(1, newReceiver);

        var createdAtActionResult = result as CreatedAtActionResult;
        Assert.IsNotNull(createdAtActionResult);
        Assert.AreEqual(201, createdAtActionResult.StatusCode);
        var createdReceiver = createdAtActionResult.Value as ReceiverDto;
        Assert.IsNotNull(createdReceiver);
        Assert.AreEqual(newReceiver.Name, createdReceiver.Name);

        _serviceMock.Verify(s => s.CreateAsync(It.IsAny<int>(), newReceiver), Times.Once);
    }


    [TestMethod]
    public async Task Test_CreateReceiver_ReturnsBadRequest() {
        var invalidReceiver = new ReceiverDto { Name = "" };
        var validationFailures = new List<ValidationFailure> { new ValidationFailure("Name", "Name is required") };

        _validatorMock.Setup(v => v.ValidateAsync(invalidReceiver, default)).ReturnsAsync(new FluentValidation.Results.ValidationResult(validationFailures));

        var result = await _controller.CreateReceiver(1, invalidReceiver);

        var badRequestResult = result as BadRequestObjectResult;
        Assert.IsNotNull(badRequestResult);
        Assert.AreEqual(400, badRequestResult.StatusCode);
    }

    [TestMethod]
    public async Task Test_Delete_ReturnsNoContent() {
        var receiverId = 1;
        _serviceMock.Setup(s => s.DeleteAsync(receiverId)).ReturnsAsync(Result.Deleted);

        var result = await _controller.Delete(receiverId);

        var noContentResult = result as NoContentResult;
        Assert.IsNotNull(noContentResult);
        Assert.AreEqual(204, noContentResult.StatusCode);

        _serviceMock.Verify(s => s.DeleteAsync(receiverId), Times.Once);
    }

    [TestMethod]
    public async Task Test_Delete_ReturnsNotFound() {
        _serviceMock.Setup(s => s.DeleteAsync(It.IsAny<int>())).ReturnsAsync(ErrorOr<Deleted>.From(new List<Error> { Error.NotFound("Receiver not found") }));

        var result = await _controller.Delete(999);

        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        _serviceMock.Verify(s => s.DeleteAsync(It.IsAny<int>()), Times.Once);
    }
}

