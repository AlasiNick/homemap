using AutoMapper;
using ErrorOr;
using Homemap.ApplicationCore.Errors;
using Homemap.ApplicationCore.Interfaces.Repositories;
using Homemap.ApplicationCore.Interfaces.Services;
using Homemap.ApplicationCore.Models;
using Homemap.ApplicationCore.Models.Devices;
using Homemap.ApplicationCore.Models.DeviceStates;
using Homemap.ApplicationCore.Models.Messaging;
using Homemap.ApplicationCore.Services;
using Homemap.Domain.Core;
using Homemap.Domain.Devices;
using Moq;

namespace ApplicationCoreTests.Services;

[TestClass]
public class DeviceServiceTests {
    private Mock<IMapper> _mapperMock;
    private Mock<IDeviceRepository> _deviceRepositoryMock;
    private Mock<ICrudRepository<Receiver>> _receiverRepositoryMock;
    private Mock<IMessagingService<DeviceStateDto>> _messagingServiceMock;
    private DeviceService _service;

    public DeviceServiceTests() {
        _mapperMock = new Mock<IMapper>();
        _deviceRepositoryMock = new Mock<IDeviceRepository>();
        _receiverRepositoryMock = new Mock<ICrudRepository<Receiver>>();
        _messagingServiceMock = new Mock<IMessagingService<DeviceStateDto>>();
        _service = new DeviceService(
            _mapperMock.Object,
            _deviceRepositoryMock.Object,
            _receiverRepositoryMock.Object,
            _messagingServiceMock.Object
        );
    }

    [TestMethod]
    public async Task Test_GetAllAsync_ReceiverDoesNotExist() {
        int receiverId = 3;
        _receiverRepositoryMock.Setup(r => r.FindByIdAsync(receiverId)).ReturnsAsync((null as Receiver));

        var result = await _service.GetAllAsync(receiverId);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.EntityNotFound($"Receiver was not found ('{receiverId}')").Code, result.FirstError.Code);

        _receiverRepositoryMock.Verify(r => r.FindByIdAsync(receiverId), Times.Once());
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(13)]
    public async Task Test_GetAllAsync_ReturnListOfDeviceDtos(int receiverId) {
        var receiver = new Receiver { Id = receiverId, Name = "Test Receiver", CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow };
        var devices = new List<Device>
        {
            new SocketDevice { Id = 1, Name = "Socket Device 1", ReceiverId = receiverId, CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow },
            new ACDevice { Id = 2, Name = "AC Device 2", ReceiverId = receiverId, CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow }
        };

        var expectedDtos = new List<DeviceDto>
        {
            new SocketDeviceDto { Id = 1, Name = "Socket Device 1", CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow },
            new ACDeviceDto { Id = 2, Name = "ACDevice 2", CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow }
        };

        _receiverRepositoryMock.Setup(r => r.FindByIdAsync(receiverId)).ReturnsAsync(receiver);
        _deviceRepositoryMock.Setup(r => r.FindAllByReceiverId(receiverId)).ReturnsAsync(devices);
        _mapperMock.Setup(m => m.Map<IReadOnlyList<DeviceDto>>(devices)).Returns(expectedDtos);

        var result = await _service.GetAllAsync(receiverId);

        Assert.IsNotNull(result);
        Assert.AreEqual(expectedDtos.Count, result.Value.Count);
        for (int i = 0; i < expectedDtos.Count; i++) {
            Assert.AreEqual(expectedDtos[i].Id, result.Value[i].Id);
            Assert.AreEqual(expectedDtos[i].Name, result.Value[i].Name);
        }

        _receiverRepositoryMock.Verify(r => r.FindByIdAsync(receiverId), Times.Once());
        _deviceRepositoryMock.Verify(r => r.FindAllByReceiverId(receiverId), Times.Once());
    }

    [TestMethod]
    public async Task Test_CreateAsync_ReceiverDoesNotExist() {
        int receiverId = 1;
        var deviceDto = new SocketDeviceDto { Name = "New Device" };
        _receiverRepositoryMock.Setup(r => r.FindByIdAsync(receiverId)).ReturnsAsync((null as Receiver));

        var result = await _service.CreateAsync(receiverId, deviceDto);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.EntityNotFound($"Receiver was not found ('{receiverId}')").Code, result.FirstError.Code);

        _receiverRepositoryMock.Verify(r => r.FindByIdAsync(receiverId), Times.Once());
    }

    [TestMethod]
    [DataRow(10)]
    [DataRow(11)]
    public async Task Test_CreateAsync_ReturnCreatedDeviceDto(int receiverId) {
        var receiver = new Receiver { Id = receiverId, Name = "Test Receiver", CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow };
        var deviceDto = new SocketDeviceDto { Name = "New Device" };
        var deviceEntity = new SocketDevice { Id = 1, Name = "New Device", Receiver = receiver, ReceiverId = receiverId, CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow };
        var expectedDeviceDto = new SocketDeviceDto { Id = deviceEntity.Id, Name = deviceEntity.Name, CreatedAt = deviceEntity.CreatedAt, LastModifiedAt = deviceEntity.LastModifiedAt };

        _receiverRepositoryMock.Setup(r => r.FindByIdAsync(receiverId)).ReturnsAsync(receiver);

        _mapperMock.Setup(m => m.Map<Device>(deviceDto)).Returns(deviceEntity);
        _deviceRepositoryMock.Setup(r => r.AddAsync(deviceEntity)).ReturnsAsync(deviceEntity);
        _deviceRepositoryMock.Setup(r => r.SaveAsync()).ReturnsAsync(true);
        _mapperMock.Setup(m => m.Map<DeviceDto>(deviceEntity)).Returns(expectedDeviceDto);

        var result = await _service.CreateAsync(receiverId, deviceDto);

        Assert.IsNotNull(result);
        Assert.AreEqual(expectedDeviceDto.Id, result.Value.Id);
        Assert.AreEqual(expectedDeviceDto.Name, result.Value.Name);
        Assert.AreEqual(expectedDeviceDto.CreatedAt, result.Value.CreatedAt);
        Assert.AreEqual(expectedDeviceDto.LastModifiedAt, result.Value.LastModifiedAt);

        _receiverRepositoryMock.Verify(r => r.FindByIdAsync(receiverId), Times.Once());
        _deviceRepositoryMock.Verify(r => r.AddAsync(deviceEntity), Times.Once());
        _deviceRepositoryMock.Verify(r => r.SaveAsync(), Times.Once());
    }

    [TestMethod]
    public async Task Test_SetStateAsync_DeviceDoesNotExist() {
        int deviceId = 1;
        var deviceStateDto = new SocketDeviceStateDto(true);
        _deviceRepositoryMock.Setup(r => r.FindByIdAsync(deviceId)).ReturnsAsync((null as Device));

        var result = await _service.SetStateAsync(deviceId, deviceStateDto);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.EntityNotFound($"Device was not found ('{deviceId}')").Code, result.FirstError.Code);

        _deviceRepositoryMock.Verify(r => r.FindByIdAsync(deviceId), Times.Once());
    }

    [TestMethod]
    public async Task Test_SetStateAsync_PublishState() {
        int deviceId = 1;
        var deviceStateDto = new SocketDeviceStateDto(true);
        var device = new SocketDevice { Id = deviceId, Name = "Test Device", CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow };

        _deviceRepositoryMock.Setup(r => r.FindByIdAsync(deviceId)).ReturnsAsync(device);

        var result = await _service.SetStateAsync(deviceId, deviceStateDto);

        Assert.AreEqual(Result.Updated, result.Value);

        _messagingServiceMock.Verify(m => m.PublishAsync( 
            $"devices/{deviceId}/set-state",
            deviceStateDto,
            It.IsAny<MessagingServicePublishOptions>()), Times.Once()); // Not sure if it is correct way of checking our device state methods
    }

    [TestMethod]
    public async Task Test_GetStateAsync_DeviceDoesNotExist() {
        int deviceId = 1;
        _deviceRepositoryMock.Setup(r => r.FindByIdAsync(deviceId)).ReturnsAsync((null as Device));

        var result = await _service.GetStateAsync(deviceId);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.EntityNotFound($"Device was not found ('{deviceId}')").Code, result.FirstError.Code);
        _deviceRepositoryMock.Verify(r => r.FindByIdAsync(deviceId), Times.Once());
    }
    
    //Don't know how to test getState
   
}

