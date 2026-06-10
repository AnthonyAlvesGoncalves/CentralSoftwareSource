using CentralSoftware.Api.Controllers;
using CentralSoftware.Application.Contract;
using CentralSoftware.Application.DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CentralSoftware.API.Test
{
    public class SoftwaresControllerTests
    {
        private readonly Mock<ISoftwareService> _mockService;
        private readonly SoftwaresController _controller;

        public SoftwaresControllerTests()
        {
            _mockService = new Mock<ISoftwareService>();
            _controller = new SoftwaresController(_mockService.Object);
        }

        #region Get All Tests

        [Fact]
        public async Task Get_DeveRetornarOkResult_ComListaDeSoftwares()
        {
            // Arrange
            var softwares = new List<SoftwareDTO>
            {
                new SoftwareDTO { Id = Guid.NewGuid(), Nome = "Software 1", Status = 1 },
                new SoftwareDTO { Id = Guid.NewGuid(), Nome = "Software 2", Status = 1 }
            };

            _mockService.Setup(s => s.GetTodosSoftwaresAsync())
                .ReturnsAsync(softwares);

            // Act
            var resultado = await _controller.Get();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(resultado);
            Assert.NotNull(okResult.Value);
            _mockService.Verify(s => s.GetTodosSoftwaresAsync(), Times.Once);
        }

        [Fact]
        public async Task Get_DeveRetornarOkResult_ComListaVazia()
        {
            // Arrange
            var softwares = new List<SoftwareDTO>();

            _mockService.Setup(s => s.GetTodosSoftwaresAsync())
                .ReturnsAsync(softwares);

            // Act
            var resultado = await _controller.Get();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(resultado);
            Assert.NotNull(okResult.Value);
        }

        #endregion

        #region Get By Id Tests

        [Fact]
        public async Task GetById_DeveRetornarOkResult_QuandoSoftwareExiste()
        {
            // Arrange
            var id = Guid.NewGuid();
            var software = new SoftwareDTO { Id = id, Nome = "Software Teste", Status = 1 };

            _mockService.Setup(s => s.GetSoftwarePorIdAsync(id))
                .ReturnsAsync(software);

            // Act
            var resultado = await _controller.Get(id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(resultado);
            Assert.Equal(software, okResult.Value);
            _mockService.Verify(s => s.GetSoftwarePorIdAsync(id), Times.Once);
        }

        [Fact]
        public async Task GetById_DeveRetornarNotFound_QuandoSoftwareNaoExiste()
        {
            // Arrange
            var id = Guid.NewGuid();

            _mockService.Setup(s => s.GetSoftwarePorIdAsync(id))
                .ReturnsAsync((SoftwareDTO)null);

            // Act
            var resultado = await _controller.Get(id);

            // Assert
            Assert.IsType<NotFoundResult>(resultado);
            _mockService.Verify(s => s.GetSoftwarePorIdAsync(id), Times.Once);
        }

        #endregion

        #region Post Tests

        [Fact]
        public async Task Post_DeveRetornarCreatedAtAction_ComNovoSoftware()
        {
            // Arrange
            var request = new CriarSoftwareDTO { Nome = "Novo Software" };
            var softwareCriado = new SoftwareDTO { Id = Guid.NewGuid(), Nome = "Novo Software", Status = 1 };

            _mockService.Setup(s => s.CriarSoftwareAsync(request))
                .ReturnsAsync(softwareCriado);

            // Act
            var resultado = await _controller.Post(request);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(resultado);
            Assert.Equal(nameof(SoftwaresController.Get), createdResult.ActionName);
            Assert.Equal(softwareCriado.Id, ((SoftwareDTO)createdResult.Value).Id);
            _mockService.Verify(s => s.CriarSoftwareAsync(request), Times.Once);
        }

        [Fact]
        public async Task Post_DeveRetornarCreatedAtAction_ComIdNoRoute()
        {
            // Arrange
            var request = new CriarSoftwareDTO { Nome = "Novo Software" };
            var id = Guid.NewGuid();
            var softwareCriado = new SoftwareDTO { Id = id, Nome = "Novo Software", Status = 1 };

            _mockService.Setup(s => s.CriarSoftwareAsync(request))
                .ReturnsAsync(softwareCriado);

            // Act
            var resultado = await _controller.Post(request);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(resultado);
            Assert.Equal(id, ((SoftwareDTO)createdResult.Value).Id);
        }

        #endregion

        #region Put Tests

        [Fact]
        public async Task Put_DeveRetornarOkResult_QuandoSoftwareExiste()
        {
            // Arrange
            var id = Guid.NewGuid();
            var request = new UpdateSoftwareDTO { Nome = "Software Atualizado" };
            var softwareAtualizado = new SoftwareDTO { Id = id, Nome = "Software Atualizado", Status = 1 };

            _mockService.Setup(s => s.UpdateSoftwareAsync(id, request))
                .ReturnsAsync(softwareAtualizado);

            // Act
            var resultado = await _controller.Put(id, request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(resultado);
            Assert.Equal(softwareAtualizado, okResult.Value);
            _mockService.Verify(s => s.UpdateSoftwareAsync(id, request), Times.Once);
        }

        [Fact]
        public async Task Put_DeveRetornarNotFound_QuandoSoftwareNaoExiste()
        {
            // Arrange
            var id = Guid.NewGuid();
            var request = new UpdateSoftwareDTO { Nome = "Software Atualizado" };

            _mockService.Setup(s => s.UpdateSoftwareAsync(id, request))
                .ReturnsAsync((SoftwareDTO)null);

            // Act
            var resultado = await _controller.Put(id, request);

            // Assert
            Assert.IsType<NotFoundResult>(resultado);
            _mockService.Verify(s => s.UpdateSoftwareAsync(id, request), Times.Once);
        }

        #endregion
    }
}
