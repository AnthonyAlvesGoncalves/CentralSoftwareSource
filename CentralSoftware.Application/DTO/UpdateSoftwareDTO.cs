using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace CentralSoftware.Application.DTO
{
    public class UpdateSoftwareDTO
    {
        [Required]
        [MinLength(5)]
        [JsonPropertyName("nome")]
        public string Nome { get; set; } = default!;
    }
}
