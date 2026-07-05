using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RandomUserMail.Models
{
    internal class Usuario
    {
        [JsonPropertyName("gender")]
        public string? Gender { get; set; }

        [JsonPropertyName("name")]
        public NombreUsuario Name { get; set; }

        [JsonPropertyName("location")]
        public UbicacionUsuario Location { get; set; }

        [JsonPropertyName("login")]
        public LoginUsuario Login { get; set; }
    }
}
