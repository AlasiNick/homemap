using Homemap.ApplicationCore.Services;
using AutoMapper;
using Moq;
using Homemap.ApplicationCore.Interfaces.Repositories;
using Homemap.Domain.Core;
namespace ApplicationCoreTests.Services;
[TestClass]
public class ProjectServiceTests
{
    private Mock<IMapper> _mapperMock;
    private Mock<ICrudRepository<Project>> _repositoryMock;
    private ProjectService _service;

    [TestInitialize]
    public void SetUp() {
        _mapperMock = new Mock<IMapper>();
        _repositoryMock = new Mock<ICrudRepository<Project>>();
        _service = new ProjectService(_mapperMock.Object, _repositoryMock.Object);
    }
    
}
