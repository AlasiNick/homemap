using Homemap.ApplicationCore.Mappings;
using AutoMapper;
using Homemap.ApplicationCore.Models.Common;
using Homemap.Domain.Common;
using Homemap.Domain.Devices;
using Homemap.ApplicationCore.Models.Devices;

namespace ApplicationCoreTests.Mappings;
[TestClass]
public class DeviceProfileTests {
    private readonly IMapper _mapper;

    public DeviceProfileTests() {
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<DeviceProfile>();
            cfg.CreateMap<AuditableEntity, AuditableEntityDto>();
            cfg.CreateMap<AuditableEntityDto, AuditableEntity>();
        });

        _mapper = configuration.CreateMapper();
    }

    [TestMethod]
    public void Test_DeviceProfile_Configuration_IsValid() {
        _mapper.ConfigurationProvider.AssertConfigurationIsValid();
    }

    [TestMethod]
    public void Test_Map_LightbulbDevice_To_LightbulbDeviceDto() {
        var device = new LightbulbDevice {
            Id = 1,
            Name = "Test Lightbulb",
            CreatedAt = DateTime.UtcNow.AddDays(-5),
            LastModifiedAt = DateTime.UtcNow.AddDays(-2)
        };
        var dto = _mapper.Map<LightbulbDeviceDto>(device);

        Assert.AreEqual(device.Id, dto.Id);
        Assert.AreEqual(device.Name, dto.Name);
        Assert.AreEqual(device.CreatedAt, dto.CreatedAt);
        Assert.AreEqual(device.LastModifiedAt, dto.LastModifiedAt);
    }

    [TestMethod]
    public void Test_Map_LightbulbDeviceDto_To_LightbulbDevice() {
        var dto = new LightbulbDeviceDto {
            Id = 1,
            Name = "Test Lightbulb"
        };

        var device = _mapper.Map<LightbulbDevice>(dto);

        Assert.AreEqual(dto.Id, device.Id);
        Assert.AreEqual(dto.Name, device.Name);
    }

    [TestMethod]
    public void Test_Map_ACDevice_To_ACDeviceDto() {
        var device = new ACDevice {
            Id = 2,
            Name = "Test AC",
            CreatedAt = DateTime.UtcNow.AddDays(-8),
            LastModifiedAt = DateTime.UtcNow.AddDays(-4)
        };

        var dto = _mapper.Map<ACDeviceDto>(device);

        Assert.AreEqual(device.Id, dto.Id);
        Assert.AreEqual(device.Name, dto.Name);
        Assert.AreEqual(device.CreatedAt, dto.CreatedAt);
        Assert.AreEqual(device.LastModifiedAt, dto.LastModifiedAt);
    }

    [TestMethod]
    public void Test_Map_ACDeviceDto_To_ACDevice() {
        var dto = new ACDeviceDto {
            Id = 2,
            Name = "Test AC"
        };
        var device = _mapper.Map<ACDevice>(dto);

        Assert.AreEqual(dto.Id, device.Id);
        Assert.AreEqual(dto.Name, device.Name);
    }

    [TestMethod]
    public void Test_Map_ThermostatDevice_To_ThermostatDeviceDto() {
        var device = new ThermostatDevice {
            Id = 3,
            Name = "Test Thermostat",
            CreatedAt = DateTime.UtcNow.AddDays(-6),
            LastModifiedAt = DateTime.UtcNow.AddDays(-3)
        };

        var dto = _mapper.Map<ThermostatDeviceDto>(device);

        Assert.AreEqual(device.Id, dto.Id);
        Assert.AreEqual(device.Name, dto.Name);
        Assert.AreEqual(device.CreatedAt, dto.CreatedAt);
        Assert.AreEqual(device.LastModifiedAt, dto.LastModifiedAt);
    }

    [TestMethod]
    public void Test_Map_ThermostatDeviceDto_To_ThermostatDevice() {

        var dto = new ThermostatDeviceDto {
            Id = 3,
            Name = "Test Thermostat"
        };

        var device = _mapper.Map<ThermostatDevice>(dto);

        Assert.AreEqual(dto.Id, device.Id);
        Assert.AreEqual(dto.Name, device.Name);
    }

    [TestMethod]
    public void Test_Map_SocketDevice_To_SocketDeviceDto() {
        var device = new SocketDevice {
            Id = 4,
            Name = "Test Socket",
            CreatedAt = DateTime.UtcNow.AddDays(-9),
            LastModifiedAt = DateTime.UtcNow.AddDays(-5)
        };

        var dto = _mapper.Map<SocketDeviceDto>(device);

        Assert.AreEqual(device.Id, dto.Id);
        Assert.AreEqual(device.Name, dto.Name);
        Assert.AreEqual(device.CreatedAt, dto.CreatedAt);
        Assert.AreEqual(device.LastModifiedAt, dto.LastModifiedAt);
    }

    [TestMethod]
    public void Test_Map_SocketDeviceDto_To_SocketDevice() {
        var dto = new SocketDeviceDto {
            Id = 4,
            Name = "Test Socket"
        };

        var device = _mapper.Map<SocketDevice>(dto);

        Assert.AreEqual(dto.Id, device.Id);
        Assert.AreEqual(dto.Name, device.Name);
    }
}

