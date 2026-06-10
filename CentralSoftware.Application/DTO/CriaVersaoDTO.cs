using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace CentralSoftware.Application.DTO
{
    public class CriaVersaoDTO
    {
        [Required]
        [JsonPropertyName("novaversao")]
        public string Versao { get; set; } = default!;
    }
}
