using FluentValidation;
using Homemap.ApplicationCore.Interfaces.Services;
using Homemap.ApplicationCore.Models;
using Homemap.WebAPI.Controllers;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPITests.ControllersTests;
[TestClass]
public class DevicesControllerTests {
    private Mock<IService<DeviceDto>> _serviceMock;
    private Mock<IValidator<DeviceDto>> _validatorMock;
    private Mock<IValidator<DeviceStateDto>> _validatorStateMock;
    private DevicesController _controller;

    public DevicesControllerTests() {
        _serviceMock = new Mock<IService<DeviceDto>>();
        _validatorMock = new Mock<IValidator<DeviceDto>>();
        _validatorStateMock = new Mock<IValidator<DeviceStateDto>>();
        // _controller = new DevicesController(_serviceMock.Object, _validatorMock.Object, _validatorStateMock.Object);
    }
}

