using Homemap.ApplicationCore.Services;
using AutoMapper;
using Moq;
using Homemap.ApplicationCore.Interfaces.Repositories;
using Homemap.Domain.Core;
using Homemap.ApplicationCore.Models;
using System.Xml.Linq;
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

    [TestMethod]
    public void Test_AddAsync() {
       var inputDto = new ProjectDto { Name = "project 34"}; //Arrange

       var result =  _service.CreateAsync(inputDto); //Act

       Assert.IsNotNull(result); // Assert
    }

    /*[DataTestMethod]
    [DataRow(1)]
    [DataRow(2)]
    public void Test_CreateAsync( int expected) {
    } */


}
