using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RandomUserMail.Models
{
    internal class MensajeCompleto
    {
        [JsonPropertyName("mail_id")]
        public int MailId { get; set; }

        [JsonPropertyName("mail_from")]
        public string? MailFrom { get; set; }

        [JsonPropertyName("mail_subject")]
        public string? MailSubject { get; set; }

        [JsonPropertyName("mail_body")]
        public string? MailBody { get; set; }

        [JsonPropertyName("mail_date")]
        public string? MailDate { get; set; }
    }
}
