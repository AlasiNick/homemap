using AutoMapper;
using Homemap.ApplicationCore.Models;
using Homemap.Domain.Core;
using Homemap.ApplicationCore.Mappings;
using Homemap.ApplicationCore.Models.Common;
using Homemap.Domain.Common;

namespace ApplicationCoreTests.Mappings;
[TestClass]
public class ReceiverProfileTests {
    private readonly IMapper _mapper;

    public ReceiverProfileTests() {
        var configuration = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<ReceiverProfile>();
            cfg.CreateMap<AuditableEntity, AuditableEntityDto>();
            cfg.CreateMap<AuditableEntityDto, AuditableEntity>();
        });

        _mapper = configuration.CreateMapper();
    }

    [TestMethod]
    public void Test_ReceiverProfile_Configuration_IsValid() {
        _mapper.ConfigurationProvider.AssertConfigurationIsValid();
    }

    [TestMethod]
    public void Test_Map_Receiver_To_ReceiverDto() {
        var receiver = new Receiver {
            Id = 1,
            Name = "Test Receiver",
            CreatedAt = DateTime.UtcNow.AddDays(-7),
            LastModifiedAt = DateTime.UtcNow.AddDays(-3)
        };

        var dto = _mapper.Map<ReceiverDto>(receiver);

        Assert.AreEqual(receiver.Id, dto.Id);
        Assert.AreEqual(receiver.Name, dto.Name);
        Assert.AreEqual(receiver.CreatedAt, dto.CreatedAt);
        Assert.AreEqual(receiver.LastModifiedAt, dto.LastModifiedAt);
    }

    [TestMethod]
    public void Test_Map_ReceiverDto_To_Receiver() {
        var dto = new ReceiverDto {
            Id = 1,
            Name = "Test Receiver"
        };

        var receiver = _mapper.Map<Receiver>(dto);

        Assert.AreEqual(dto.Id, receiver.Id);
        Assert.AreEqual(dto.Name, receiver.Name);
    }
}

