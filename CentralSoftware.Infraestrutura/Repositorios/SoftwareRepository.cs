using CentralSoftware.Domain.Entidades;
using CentralSoftware.Infrastructure.Contratos;
using CentralSoftware.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CentralSoftware.Infrastructure.Repositories
{
    public class SoftwareRepository : ISoftwareRepository
    {
        private readonly SoftwareDbContext _context;

        public SoftwareRepository(SoftwareDbContext context)
        {
            _context = context;
        }

        public async Task AdicionaSoftwareAsync(Software software)
        {
            await _context.Softwares.AddAsync(software);
        }

        public async Task<IEnumerable<Software>> GetSoftwaresTodosAsync()
        {
            return await _context.Softwares
                .Include(s => s.VersaoSoftwares)
                .ToListAsync();
        }
        public async Task AdicionaVersao(VersaoSoftware versaoSoftware)
        {
            await _context.Versoes.AddAsync(versaoSoftware);
        }
        public async Task<Software?> GetSoftwareAsync(Guid id)
        {
            // Include the private field collection
            return await _context.Softwares
            .Include(s => s.VersaoSoftwares)
            .FirstOrDefaultAsync(s => s.Id == id);
        }

        public Task AtualizaSoftwareAsync(Software software)
        {
            _context.Softwares.Update(software);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}