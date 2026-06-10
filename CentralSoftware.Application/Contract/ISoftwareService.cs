using CentralSoftware.Application.DTO;

namespace CentralSoftware.Application.Contract
{
    public interface ISoftwareService
    {
        Task<IEnumerable<SoftwareDTO>> GetTodosSoftwaresAsync();
        Task<SoftwareDTO?> GetSoftwarePorIdAsync(Guid id);
        Task<SoftwareDTO> CriarSoftwareAsync(CriarSoftwareDTO softwareDTO);
        Task<SoftwareDTO?> UpdateSoftwareAsync(Guid id, UpdateSoftwareDTO novoSoftware);
        Task<bool> DesativarSoftwareAsync(Guid id);
        Task<VersaoSoftwareDTO?> AdicionaVersaoAsync(Guid id, string nomeVersao);
    }
}
