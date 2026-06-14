using CentralSoftware.Application.Contract;
using CentralSoftware.Application.DTO;
using CentralSoftware.Domain.Entidades;
using CentralSoftware.Infrastructure.Contratos;

namespace CentralSoftware.Application.Services
{
    public class SoftwareService : ISoftwareService
    {
        private readonly ISoftwareRepository _softwareRepository;

        public SoftwareService(ISoftwareRepository softwareRepository)
        {
            _softwareRepository = softwareRepository;
        }
        public async Task<IEnumerable<SoftwareDTO>> GetTodosSoftwaresAsync()
        {
            var softwares = await _softwareRepository.GetSoftwaresTodosAsync();
            return softwares.Select(MapeamentoDTO);
        }
        public async Task<SoftwareDTO?> GetSoftwarePorIdAsync(Guid id)
        {
            var software = await _softwareRepository.GetSoftwareAsync(id);
            if (software == null)
            {
                return null;
            }
            return MapeamentoDTO(software);
        }
        public async Task<SoftwareDTO> CriarSoftwareAsync(CriarSoftwareDTO softwareDTO)
        {
            var software = Software.NovoSoftware(softwareDTO.Nome);
            await _softwareRepository.AdicionaSoftwareAsync(software);
            await _softwareRepository.SaveChangesAsync();
            return MapeamentoDTO(software);
        }
        public async Task<SoftwareDTO?> UpdateSoftwareAsync(Guid id, UpdateSoftwareDTO novoSoftware)
        {
            var software = await _softwareRepository.GetSoftwareAsync(id);
            if (software == null)
            {
                return null;
            }
            software.AtualizarSoftware(novoSoftware.Nome);
            await _softwareRepository.AtualizaSoftwareAsync(software);
            await _softwareRepository.SaveChangesAsync();
            return MapeamentoDTO(software);
        }
        public async Task<bool> DesativarSoftwareAsync(Guid id)
        {
            var software = await _softwareRepository.GetSoftwareAsync(id);
            if (software == null)
            {
                return false;
            }
            software.DesativarSoftware();
            await _softwareRepository.AtualizaSoftwareAsync(software);
            await _softwareRepository.SaveChangesAsync();
            return true;
        }
        public async Task<VersaoSoftwareDTO?> AdicionaVersaoAsync(Guid id, string nomeVersao)
        {
            var software = await _softwareRepository.GetSoftwareAsync(id);
            if (software == null)
            {
                return null;
            }
            var novaVersao = software.AdicionaVersao(nomeVersao);
            await _softwareRepository.AdicionaVersao(novaVersao);
            await _softwareRepository.SaveChangesAsync();
            return new VersaoSoftwareDTO
            {
                Id = novaVersao.Id,
                Versao = novaVersao.Versao,
                DataLancamento = novaVersao.DataLancamento,
                Situacao = novaVersao.Situacao
            };
        }
        private static SoftwareDTO MapeamentoDTO(Software s) =>
            new SoftwareDTO
            {
                Id = s.Id,
                Nome = s.Nome,
                Status = (int)s.StatusAtual,
                DataCriacao = s.DataCriacao,
                UltimaAtualizacao = s.UltimaAtualizacao,
                Versoes = s.VersaoSoftwares.Select(v => new VersaoSoftwareDTO
                {
                    Id = v.Id,
                    Versao = v.Versao,
                    DataLancamento = v.DataLancamento,
                    Situacao = v.Situacao
                })
            };
    }
}
