using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RandomUserMail.Models
{
    internal class RespuestaListaMensajes
    {
        [JsonPropertyName("list")]
        public List<MensajeResumen> Mensajes { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("sid_token")]
        public string SidToken { get; set; }
    }
}
