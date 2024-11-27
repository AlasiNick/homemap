using AutoMapper;
using Homemap.ApplicationCore.Errors;
using Homemap.ApplicationCore.Interfaces.Repositories;
using Homemap.ApplicationCore.Models;
using Homemap.Domain.Core;
using Moq;

namespace ApplicationCoreTests.Services;

[TestClass]
public class ReceiverServiceTests {
    private Mock<IMapper> _mapperMock;
    private Mock<IReceiverRepository> _receiverRepositoryMock;
    private Mock<ICrudRepository<Project>> _projectRepositoryMock;
    private ReceiverService _service;

    public ReceiverServiceTests() {
        _mapperMock = new Mock<IMapper>();
        _receiverRepositoryMock = new Mock<IReceiverRepository>();
        _projectRepositoryMock = new Mock<ICrudRepository<Project>>();
        _service = new ReceiverService(_mapperMock.Object, _receiverRepositoryMock.Object, _projectRepositoryMock.Object);
    }

    [TestMethod]
    public async Task Test_GetAllAsync_ProjectDoesNotExist() {
        int projectId = 2;
        _projectRepositoryMock.Setup(r => r.FindByIdAsync(projectId)).ReturnsAsync((null as Project));

        var result = await _service.GetAllAsync(projectId);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.EntityNotFound($"Project was not found ('{projectId}')").Code, result.FirstError.Code);

        _projectRepositoryMock.Verify(r => r.FindByIdAsync(projectId), Times.Once());
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    public async Task Test_GetAllAsync_ReturnListOfReceiverDtos(int projectId) {
        var project = new Project { Id = projectId, Name = "Test Project", CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow };
        var receivers = new List<Receiver>
        {
            new Receiver { Id = 1, Name = "Receiver 1", ProjectId = projectId, CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow },
            new Receiver { Id = 2, Name = "Receiver 2", ProjectId = projectId, CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow }
        };

        var expectedDtos = new List<ReceiverDto>
        {
            new ReceiverDto { Id = 1, Name = "Receiver 1", CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow },
            new ReceiverDto { Id = 2, Name = "Receiver 2", CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow }
        };

        _projectRepositoryMock.Setup(r => r.FindByIdAsync(projectId)).ReturnsAsync(project);
        _receiverRepositoryMock.Setup(r => r.FindAllByProjectId(projectId)).ReturnsAsync(receivers);
        _mapperMock.Setup(m => m.Map<IReadOnlyList<ReceiverDto>>(receivers)).Returns(expectedDtos);

        var result = await _service.GetAllAsync(projectId);

        Assert.IsNotNull(result);
        Assert.AreEqual(expectedDtos.Count, result.Value.Count);
        for (int i = 0; i < expectedDtos.Count; i++) {
            Assert.AreEqual(expectedDtos[i].Id, result.Value[i].Id);
            Assert.AreEqual(expectedDtos[i].Name, result.Value[i].Name);
        }

        _projectRepositoryMock.Verify(r => r.FindByIdAsync(projectId), Times.Once());
        _receiverRepositoryMock.Verify(r => r.FindAllByProjectId(projectId), Times.Once());
    }

    [TestMethod]
    public async Task Test_CreateAsync_ProjectDoesNotExist() {
        int projectId = 1;
        var receiverDto = new ReceiverDto { Name = "New Receiver" };
        _projectRepositoryMock.Setup(r => r.FindByIdAsync(projectId)).ReturnsAsync(null as Project);

        var result = await _service.CreateAsync(projectId, receiverDto);

        Assert.IsTrue(result.IsError);
        Assert.AreEqual(UserErrors.EntityNotFound($"Project was not found ('{projectId}')").Code, result.FirstError.Code);

        _projectRepositoryMock.Verify(r => r.FindByIdAsync(projectId), Times.Once());
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    public async Task Test_CreateAsync_ReturnCreatedReceiverDto(int projectId) {
        var project = new Project { Id = projectId, Name = "Test Project", CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow };
        var receiverDto = new ReceiverDto { Name = "New Receiver" };
        var receiverEntity = new Receiver { Id = 1, Name = "New Receiver", Project = project, ProjectId = projectId, CreatedAt = DateTime.UtcNow, LastModifiedAt = DateTime.UtcNow };
        var expectedReceiverDto = new ReceiverDto { Id = receiverEntity.Id, Name = receiverEntity.Name, CreatedAt = receiverEntity.CreatedAt, LastModifiedAt = receiverEntity.LastModifiedAt };

        _projectRepositoryMock.Setup(r => r.FindByIdAsync(projectId)).ReturnsAsync(project);
        _mapperMock.Setup(m => m.Map<Receiver>(receiverDto)).Returns(receiverEntity);
        _receiverRepositoryMock.Setup(r => r.AddAsync(receiverEntity)).ReturnsAsync(receiverEntity);
        _receiverRepositoryMock.Setup(r => r.SaveAsync()).ReturnsAsync(true);
        _mapperMock.Setup(m => m.Map<ReceiverDto>(receiverEntity)).Returns(expectedReceiverDto);

        var result = await _service.CreateAsync(projectId, receiverDto);

        Assert.IsNotNull(result);
        Assert.AreEqual(expectedReceiverDto.Id, result.Value.Id);
        Assert.AreEqual(expectedReceiverDto.Name, result.Value.Name);
        Assert.AreEqual(expectedReceiverDto.CreatedAt, result.Value.CreatedAt);
        Assert.AreEqual(expectedReceiverDto.LastModifiedAt, result.Value.LastModifiedAt);

        _projectRepositoryMock.Verify(r => r.FindByIdAsync(projectId), Times.Once());
        _receiverRepositoryMock.Verify(r => r.AddAsync(receiverEntity), Times.Once());
        _receiverRepositoryMock.Verify(r => r.SaveAsync(), Times.Once());
    }
}
