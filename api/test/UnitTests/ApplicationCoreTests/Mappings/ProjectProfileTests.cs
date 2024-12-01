using Homemap.ApplicationCore.Mappings;
using AutoMapper;
using Homemap.ApplicationCore.Models;
using Homemap.Domain.Core;
using Homemap.ApplicationCore.Models.Common;
using Homemap.Domain.Common;

namespace ApplicationCoreTests.Mappings;
[TestClass]
public class ProjectProfileTests {
    private readonly IMapper _mapper;


    public ProjectProfileTests() {
        var configuration = new MapperConfiguration(cfg => {
            cfg.AddProfile<ProjectProfile>();
            cfg.CreateMap<AuditableEntity, AuditableEntityDto>();
            cfg.CreateMap<AuditableEntityDto, AuditableEntity>();
        });

        _mapper = configuration.CreateMapper();
    }

    [TestMethod]
    public void Test_ProjectProfile_Configuration_IsValid() {
        _mapper.ConfigurationProvider.AssertConfigurationIsValid();
    }

    [TestMethod]
    public void Test_Map_Project_To_ProjectDto() {
        var project = new Project {
            Id = 1,
            Name = "Test Project",
            CreatedAt = DateTime.UtcNow.AddDays(-15),
            LastModifiedAt = DateTime.UtcNow.AddDays(-10)
        };

        var dto = _mapper.Map<ProjectDto>(project);

        Assert.AreEqual(project.Id, dto.Id);
        Assert.AreEqual(project.Name, dto.Name);
        Assert.AreEqual(project.CreatedAt, dto.CreatedAt);
        Assert.AreEqual(project.LastModifiedAt, dto.LastModifiedAt);
    }

    [TestMethod]
    public void Test_Map_ProjectDto_To_Project() {
        var dto = new ProjectDto {
            Id = 1,
            Name = "Test Project"
        };
        var project = _mapper.Map<Project>(dto);

        Assert.AreEqual(dto.Id, project.Id);
        Assert.AreEqual(dto.Name, project.Name);
    }
}
