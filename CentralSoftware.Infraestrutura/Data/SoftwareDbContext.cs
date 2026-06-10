using CentralSoftware.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using System;

namespace CentralSoftware.Infrastructure
{
    public class SoftwareDbContext : DbContext
    {
        public SoftwareDbContext(DbContextOptions<SoftwareDbContext> options) : base(options) { }

        public DbSet<Software> Softwares { get; set; } = null!;
        public DbSet<VersaoSoftware> Versoes { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Software>(b =>
            {
                b.HasKey(s => s.Id);
                b.Property(s => s.Nome).IsRequired();
                b.Property(s => s.StatusAtual).IsRequired();
                b.Property(s => s.DataCriacao).IsRequired();
                b.Property(s => s.UltimaAtualizacao).IsRequired(false);
                b.Property(s => s.DataDesativacao).IsRequired(false);

                b.HasMany(s => s.VersaoSoftwares)
                 .WithOne()
                 .HasForeignKey(v => v.SoftwareId)
                 .IsRequired();

                b.Navigation(s => s.VersaoSoftwares).UsePropertyAccessMode(PropertyAccessMode.Field);
            });

            modelBuilder.Entity<VersaoSoftware>(b =>
            {
                b.HasKey(v => v.Id);
                b.Property(v => v.Versao).IsRequired();
                b.Property(v => v.SoftwareId).IsRequired();
                b.Property(v => v.DataLancamento).IsRequired();
                b.Property(v => v.DataDepreciacao).IsRequired(false);
                b.Property(v => v.Situacao).IsRequired();
            });
        }
    }
}

