using ErrorOr;
using FluentValidation;
using FluentValidation.Results;
using Homemap.ApplicationCore.Interfaces.Services;
using Homemap.ApplicationCore.Models;
using Homemap.ApplicationCore.Models.DeviceStates;
using Homemap.ApplicationCore.Models.Devices;
using Homemap.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Net.Sockets;

namespace WebAPITests.ControllersTests;
[TestClass]
public class DevicesControllerTests {
    private Mock<IDeviceService> _serviceMock;
    private Mock<IValidator<DeviceDto>> _deviceValidatorMock;
    private Mock<IValidator<StateDto>> _deviceStateValidatorMock;
    private DevicesController _controller;

    public DevicesControllerTests() {
        _serviceMock = new Mock<IDeviceService>();
        _deviceValidatorMock = new Mock<IValidator<DeviceDto>>();
        _deviceStateValidatorMock = new Mock<IValidator<StateDto>>();
        _controller = new DevicesController(_serviceMock.Object, _deviceValidatorMock.Object, _deviceStateValidatorMock.Object);
    }

    [TestMethod]
    public async Task Test_GetAllByReceiver_ReturnsOkResultWithDevices() {
        var devices = new List<DeviceDto> { new ACDeviceDto { Id = 1, Name = "AC Device 1", CreatedAt = DateTime.UtcNow.AddDays(-1), LastModifiedAt = DateTime.UtcNow.AddHours(-3) } };
        _serviceMock.Setup(s => s.GetAllAsync(It.IsAny<int>())).ReturnsAsync(devices);

        var result = await _controller.GetAllByReceiver(1);

        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult.StatusCode);
        var returnedDevices = okResult.Value as IReadOnlyList<DeviceDto>;
        Assert.IsNotNull(returnedDevices);
        Assert.AreEqual(1, returnedDevices.Count);
        Assert.AreEqual(devices[0].CreatedAt, returnedDevices[0].CreatedAt);
        Assert.AreEqual(devices[0].LastModifiedAt, returnedDevices[0].LastModifiedAt);

        _serviceMock.Verify(s => s.GetAllAsync(It.IsAny<int>()), Times.Once);
    }

    [TestMethod]
    public async Task Test_GetById_ReturnsNotFound() {
        _serviceMock.Setup(s => s.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(ErrorOr<DeviceDto>.From(new List<Error> { Error.NotFound("Device not found") }));

        var result = await _controller.GetById(999);

        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        _serviceMock.Verify(s => s.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [TestMethod]
    public async Task Test_GetById_ReturnsOkResult() {
        int deviceId = 1;
        var expectedDevice = new LightbulbDeviceDto { Id = deviceId, Name = "Device 1", CreatedAt = DateTime.UtcNow.AddDays(-1), LastModifiedAt = DateTime.UtcNow.AddHours(-3) };

        _serviceMock.Setup(s => s.GetByIdAsync(deviceId)).ReturnsAsync(expectedDevice);

        var result = await _controller.GetById(deviceId);

        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(expectedDevice.Id, result.Value.Id);
        Assert.AreEqual(expectedDevice.Name, result.Value.Name);
        Assert.AreEqual(expectedDevice.CreatedAt, result.Value.CreatedAt);
        Assert.AreEqual(expectedDevice.LastModifiedAt, result.Value.LastModifiedAt);

        _serviceMock.Verify(s => s.GetByIdAsync(deviceId), Times.Once);
    }

    [TestMethod]
    public async Task Test_GetStateById_ReturnsNotFound() {
        _serviceMock.Setup(s => s.GetStateAsync(It.IsAny<int>())).ReturnsAsync(ErrorOr<StateDto>.From(new List<Error> { Error.NotFound("Device state not found") }));

        var result = await _controller.GetStateById(999);

        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
        _serviceMock.Verify(s => s.GetStateAsync(It.IsAny<int>()), Times.Once);
    }

    [TestMethod]
    public async Task Test_GetStateById_ReturnsOkResult() {
        int deviceId = 1;
        var expectedState = new SocketDeviceStateDto(true);

        _serviceMock.Setup(s => s.GetStateAsync(deviceId)).ReturnsAsync(expectedState);

        var result = await _controller.GetStateById(deviceId);

        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(expectedState.IsTurnedOn, result.Value.IsTurnedOn);

        _serviceMock.Verify(s => s.GetStateAsync(deviceId), Times.Once);
    }

    [TestMethod]
    public async Task Test_CreateDevice_ReturnsCreated() {
        var newDevice = new ThermostatDeviceDto { Name = "New Device", CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow };
        _deviceValidatorMock.Setup(v => v.ValidateAsync(newDevice, default)).ReturnsAsync(new ValidationResult());
        _serviceMock.Setup(s => s.CreateAsync(It.IsAny<int>(), newDevice)).ReturnsAsync(newDevice);

        var result = await _controller.CreateDevice(1, newDevice);

        var createdAtActionResult = result as CreatedAtActionResult;
        Assert.IsNotNull(createdAtActionResult);
        Assert.AreEqual(201, createdAtActionResult.StatusCode);
        var createdDevice = createdAtActionResult.Value as DeviceDto;
        Assert.IsNotNull(createdDevice);
        Assert.AreEqual(newDevice.CreatedAt, createdDevice.CreatedAt);
        Assert.AreEqual(newDevice.LastModifiedAt, createdDevice.LastModifiedAt);

        _serviceMock.Verify(s => s.CreateAsync(It.IsAny<int>(), newDevice), Times.Once);
    }

    [TestMethod]
    public async Task Test_CreateDevice_ReturnsBadRequest() {
        var invalidDevice = new LightbulbDeviceDto { Name = "" };
        var validationFailures = new List<ValidationFailure> { new ValidationFailure("Name", "Name is required") };

        _deviceValidatorMock.Setup(v => v.ValidateAsync(invalidDevice, default)).ReturnsAsync(new ValidationResult(validationFailures));

        var result = await _controller.CreateDevice(1, invalidDevice);

        var badRequestResult = result as BadRequestObjectResult;
        Assert.IsNotNull(badRequestResult);
        Assert.AreEqual(400, badRequestResult.StatusCode);
    }

    [TestMethod]
    public async Task Test_SetStateById_ReturnsNoContent() {
        var deviceStateDto = new SocketDeviceStateDto(true);
        _deviceStateValidatorMock.Setup(v => v.ValidateAsync(deviceStateDto, default)).ReturnsAsync(new ValidationResult());
        _serviceMock.Setup(s => s.SetStateAsync(It.IsAny<int>(), deviceStateDto)).ReturnsAsync(Result.Updated);

        var result = await _controller.SetStateById(1, deviceStateDto);

        var noContentResult = result as NoContentResult;
        Assert.IsNotNull(noContentResult);
        Assert.AreEqual(204, noContentResult.StatusCode);

        _serviceMock.Verify(s => s.SetStateAsync(It.IsAny<int>(), deviceStateDto), Times.Once);
    }

    [TestMethod]
    public async Task Test_SetStateById_ReturnsBadRequest() {
        var invalidDeviceStateDto = new ACDeviceStateDto(false,25);
        var validationFailures = new List<ValidationFailure> { new ValidationFailure("State", "State is required") };

        _deviceStateValidatorMock.Setup(v => v.ValidateAsync(invalidDeviceStateDto, default)).ReturnsAsync(new ValidationResult(validationFailures));

        var result = await _controller.SetStateById(1, invalidDeviceStateDto);

        var badRequestResult = result as BadRequestObjectResult;
        Assert.IsNotNull(badRequestResult);
        Assert.AreEqual(400, badRequestResult.StatusCode);
    }

    [TestMethod]
    public async Task Test_Delete_ReturnsNoContent() {
        var deviceId = 1;
        _serviceMock.Setup(s => s.DeleteAsync(deviceId)).ReturnsAsync(Result.Deleted);

        var result = await _controller.Delete(deviceId);

        var noContentResult = result as NoContentResult;
        Assert.IsNotNull(noContentResult);
        Assert.AreEqual(204, noContentResult.StatusCode);

        _serviceMock.Verify(s => s.DeleteAsync(deviceId), Times.Once);
    }

    [TestMethod]
    public async Task Test_Delete_ReturnsNotFound() {
        _serviceMock.Setup(s => s.DeleteAsync(It.IsAny<int>())).ReturnsAsync(ErrorOr<Deleted>.From(new List<Error> { Error.NotFound("Device not found") }));

        var result = await _controller.Delete(999);

        Assert.IsNotNull(result);
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        _serviceMock.Verify(s => s.DeleteAsync(It.IsAny<int>()), Times.Once);
    }
}


