using CentralSoftware.Application.DTO;
using CentralSoftware.Application.Services;
using CentralSoftware.Domain.Entidades;
using CentralSoftware.Infrastructure.Contratos;
using Moq;

namespace CentralSoftware.API.Test
{
    public class SoftwareServiceTests
    {
        private readonly Mock<ISoftwareRepository> _mockRepository;
        private readonly SoftwareService _service;

        public SoftwareServiceTests()
        {
            _mockRepository = new Mock<ISoftwareRepository>();
            _service = new SoftwareService(_mockRepository.Object);
        }

        #region GetTodosSoftwaresAsync Tests

        [Fact]
        public async Task GetTodosSoftwaresAsync_DeveRetornarListaDeSoftwaresDTO()
        {
            // Arrange
            var softwares = new List<Software>
            {
                Software.NovoSoftware("Software 1"),
                Software.NovoSoftware("Software 2")
            };

            _mockRepository.Setup(r => r.GetSoftwaresTodosAsync())
                .ReturnsAsync(softwares);

            // Act
            var resultado = await _service.GetTodosSoftwaresAsync();

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(2, resultado.Count());
            _mockRepository.Verify(r => r.GetSoftwaresTodosAsync(), Times.Once);
        }

        [Fact]
        public async Task GetTodosSoftwaresAsync_DeveRetornarListaVazia_QuandoNaoExistemSoftwares()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetSoftwaresTodosAsync())
                .ReturnsAsync(new List<Software>());

            // Act
            var resultado = await _service.GetTodosSoftwaresAsync();

            // Assert
            Assert.NotNull(resultado);
            Assert.Empty(resultado);
        }

        #endregion

        #region GetSoftwarePorIdAsync Tests

        [Fact]
        public async Task GetSoftwarePorIdAsync_DeveRetornarSoftware_QuandoExiste()
        {
            // Arrange
            var id = Guid.NewGuid();
            var software = Software.NovoSoftware("Software Teste");

            _mockRepository.Setup(r => r.GetSoftwareAsync(id))
                .ReturnsAsync(software);

            // Act
            var resultado = await _service.GetSoftwarePorIdAsync(id);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal("Software Teste", resultado.Nome);
            _mockRepository.Verify(r => r.GetSoftwareAsync(id), Times.Once);
        }

        [Fact]
        public async Task GetSoftwarePorIdAsync_DeveRetornarNull_QuandoNaoExiste()
        {
            // Arrange
            var id = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetSoftwareAsync(id))
                .ReturnsAsync((Software)null);

            // Act
            var resultado = await _service.GetSoftwarePorIdAsync(id);

            // Assert
            Assert.Null(resultado);
        }

        #endregion

        #region CriarSoftwareAsync Tests

        [Fact]
        public async Task CriarSoftwareAsync_DeveAdicionarSoftware_ComDadosValidos()
        {
            // Arrange
            var criarDTO = new CriarSoftwareDTO { Nome = "Novo Software" };

            _mockRepository.Setup(r => r.AdicionaSoftwareAsync(It.IsAny<Software>()))
                .Returns(Task.CompletedTask);
            _mockRepository.Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            var resultado = await _service.CriarSoftwareAsync(criarDTO);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal("Novo Software", resultado.Nome);
            _mockRepository.Verify(r => r.AdicionaSoftwareAsync(It.IsAny<Software>()), Times.Once);
            _mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        #endregion

        #region UpdateSoftwareAsync Tests

        [Fact]
        public async Task UpdateSoftwareAsync_DeveAtualizarSoftware_QuandoExiste()
        {
            // Arrange
            var id = Guid.NewGuid();
            var software = Software.NovoSoftware("Software Original");
            var updateDTO = new UpdateSoftwareDTO { Nome = "Software Atualizado" };

            _mockRepository.Setup(r => r.GetSoftwareAsync(id))
                .ReturnsAsync(software);
            _mockRepository.Setup(r => r.AtualizaSoftwareAsync(It.IsAny<Software>()))
                .Returns(Task.CompletedTask);
            _mockRepository.Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            var resultado = await _service.UpdateSoftwareAsync(id, updateDTO);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal("Software Atualizado", resultado.Nome);
            _mockRepository.Verify(r => r.GetSoftwareAsync(id), Times.Once);
            _mockRepository.Verify(r => r.AtualizaSoftwareAsync(It.IsAny<Software>()), Times.Once);
            _mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateSoftwareAsync_DeveRetornarNull_QuandoSoftwareNaoExiste()
        {
            // Arrange
            var id = Guid.NewGuid();
            var updateDTO = new UpdateSoftwareDTO { Nome = "Software Atualizado" };

            _mockRepository.Setup(r => r.GetSoftwareAsync(id))
                .ReturnsAsync((Software)null);

            // Act
            var resultado = await _service.UpdateSoftwareAsync(id, updateDTO);

            // Assert
            Assert.Null(resultado);
            _mockRepository.Verify(r => r.AtualizaSoftwareAsync(It.IsAny<Software>()), Times.Never);
        }

        #endregion

        #region DesativarSoftwareAsync Tests

        [Fact]
        public async Task DesativarSoftwareAsync_DeveDesativarSoftware_QuandoExiste()
        {
            // Arrange
            var id = Guid.NewGuid();
            var software = Software.NovoSoftware("Software Teste");

            _mockRepository.Setup(r => r.GetSoftwareAsync(id))
                .ReturnsAsync(software);
            _mockRepository.Setup(r => r.AtualizaSoftwareAsync(It.IsAny<Software>()))
                .Returns(Task.CompletedTask);
            _mockRepository.Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            var resultado = await _service.DesativarSoftwareAsync(id);

            // Assert
            Assert.True(resultado);
            _mockRepository.Verify(r => r.GetSoftwareAsync(id), Times.Once);
            _mockRepository.Verify(r => r.AtualizaSoftwareAsync(It.IsAny<Software>()), Times.Once);
            _mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DesativarSoftwareAsync_DeveRetornarFalse_QuandoSoftwareNaoExiste()
        {
            // Arrange
            var id = Guid.NewGuid();

            _mockRepository.Setup(r => r.GetSoftwareAsync(id))
                .ReturnsAsync((Software)null);

            // Act
            var resultado = await _service.DesativarSoftwareAsync(id);

            // Assert
            Assert.False(resultado);
            _mockRepository.Verify(r => r.AtualizaSoftwareAsync(It.IsAny<Software>()), Times.Never);
        }

        #endregion

        #region AdicionaVersaoAsync Tests

        [Fact]
        public async Task AdicionaVersaoAsync_DeveAdicionarVersao_QuandoSoftwareExiste()
        {
            // Arrange
            var id = Guid.NewGuid();
            var software = Software.NovoSoftware("Software Teste");

            _mockRepository.Setup(r => r.GetSoftwareAsync(id))
                .ReturnsAsync(software);
            _mockRepository.Setup(r => r.AtualizaSoftwareAsync(It.IsAny<Software>()))
                .Returns(Task.CompletedTask);
            _mockRepository.Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            var resultado = await _service.AdicionaVersaoAsync(id, "1.0.0");

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal("1.0.0", resultado.Versao);
            _mockRepository.Verify(r => r.GetSoftwareAsync(id), Times.Once);
            _mockRepository.Verify(r => r.AtualizaSoftwareAsync(It.IsAny<Software>()), Times.Once);
            _mockRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task AdicionaVersaoAsync_DeveRetornarNull_QuandoSoftwareNaoExiste()
        {
            // Arrange
            var id = Guid.NewGuid();

            _mockRepository.Setup(r => r.GetSoftwareAsync(id))
                .ReturnsAsync((Software)null);

            // Act
            var resultado = await _service.AdicionaVersaoAsync(id, "1.0.0");

            // Assert
            Assert.Null(resultado);
            _mockRepository.Verify(r => r.AtualizaSoftwareAsync(It.IsAny<Software>()), Times.Never);
        }

        #endregion
    }
}
