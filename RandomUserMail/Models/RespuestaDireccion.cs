using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RandomUserMail.Models
{
    internal class RespuestaDireccion
    {
        [JsonPropertyName("email_addr")]
        public string EmailAddress { get; set;}

        [JsonPropertyName("sid_token")]
        public string SidToken { get; set;}
    }
}
