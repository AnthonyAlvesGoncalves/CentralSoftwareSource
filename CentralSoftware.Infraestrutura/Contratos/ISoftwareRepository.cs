using CentralSoftware.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace CentralSoftware.Infrastructure.Contratos
{
    public interface ISoftwareRepository
    {
        Task<IEnumerable<Software>> GetSoftwaresTodosAsync();
        Task<Software?> GetSoftwareAsync(Guid id);
        Task AdicionaSoftwareAsync (Software software);
        Task AtualizaSoftwareAsync(Software software);
        Task AdicionaVersao(VersaoSoftware versaoSoftware);
        Task SaveChangesAsync();
    }
}
