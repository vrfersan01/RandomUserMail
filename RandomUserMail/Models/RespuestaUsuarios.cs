using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RandomUserMail.Models
{
    internal class RespuestaUsuarios
    {
        [JsonPropertyName("results")]
        public List<Usuario> Results {  get; set; }
    }
}
