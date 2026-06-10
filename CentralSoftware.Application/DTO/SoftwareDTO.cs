using CentralSoftware.Domain.ENUM;
using System;
using System.Collections.Generic;
using System.Text;

namespace CentralSoftware.Application.DTO
{
    public class SoftwareDTO
    {
        public Guid Id { get; set; }
        public string? Nome { get; set; }
        public int Status { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? UltimaAtualizacao { get; set; }
        public IEnumerable<VersaoSoftwareDTO>? Versoes { get; set; }
    }
    public class VersaoSoftwareDTO
    {
        public Guid Id { get; set; }
        public string? Versao { get;  set; }
        public DateTime? DataLancamento { get; set; }
        public DateTime DataDepreciacao { get; set; }
        public Status Situacao { get; set; }
    }
}
