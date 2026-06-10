using CentralSoftware.Domain.ENUM;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CentralSoftware.Domain.Entidades
{
    [Table("VersoesSoftware", Schema = "dbo")]
    public class VersaoSoftware
    {
        public Guid Id { get; private set; }
        public Guid SoftwareId { get; private set; }
        public string? Versao { get; private set; }
        public DateTime? DataLancamento { get; private set; }
        public Status Situacao { get; private set; }
        public DateTime? DataDepreciacao { get; private set; }

        private VersaoSoftware() { }

        public static VersaoSoftware CriarNovaVersao(Guid softwareId, string nomeVersao )
        {
            if(string.IsNullOrEmpty(nomeVersao) || nomeVersao.Length < 1)
                throw new ArgumentException("O nome da versão é obrigatório.");
            
            return new VersaoSoftware
            {
                Id = Guid.NewGuid(),
                SoftwareId = softwareId,
                Versao = nomeVersao,
                DataLancamento = DateTime.UtcNow,
                Situacao = Status.Ativo
            };
        }
        public void DesativarVersao()
        {
            if(Situacao == Status.Depreciado)
            {
                throw new ArgumentException("A versão já está desativada.");
            }
            Situacao = Status.Depreciado;
            DataDepreciacao = DateTime.UtcNow;
        }
    }
}
