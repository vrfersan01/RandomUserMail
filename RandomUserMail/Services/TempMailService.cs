using RandomUserMail.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RandomUserMail.Services
{
    internal class TempMailService
    {
        public async Task<RespuestaDireccion?> GenerarDireccionAsync()
        {
            RespuestaDireccion? respuesta = null;
            string url = "https://api.guerrillamail.com/ajax.php?f=get_email_address";
            using HttpClient client = new HttpClient();
            try
            {
                string json = await client.GetStringAsync(url);
                
                respuesta = JsonSerializer.Deserialize<RespuestaDireccion>(json);
                
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Error de red: {ex.Message}");
            }
            catch (JsonException ex)
            {
                MessageBox.Show($"Error al leer los datos: {ex.Message}");
            }

            return respuesta;
        }

        public async Task<RespuestaListaMensajes?> ListarMensajesAsync(string sidToken)
        {
            
            
            RespuestaListaMensajes? respuesta = null;
            string url = $"https://api.guerrillamail.com/" +
                $"ajax.php?f=get_email_list&offset=" +
                $"0&sid_token={Uri.EscapeDataString(sidToken)}";
            using HttpClient client = new HttpClient();

            try
            {
                string json = await client.GetStringAsync(url);
                
                
                respuesta = JsonSerializer.Deserialize<RespuestaListaMensajes>(json);
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Error de red: {ex.Message}");
            }
            catch (JsonException ex)
            {
                MessageBox.Show($"Error al leer los datos: {ex.Message}");
            }
            return respuesta;
        }

        public async Task<MensajeCompleto?> LeerMensajeAsync(int emailId, string sidToken)
        {
            MensajeCompleto? respuesta = null;
            string url = $"https://api.guerrillamail.com/ajax.php?f=fetch_email&email_id={emailId}&sid_token={Uri.EscapeDataString(sidToken)}";
            using HttpClient client = new HttpClient();
            try
            {
                string json = await client.GetStringAsync(url);
                
                respuesta = JsonSerializer.Deserialize<MensajeCompleto>(json);
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Error de red: {ex.Message}");
            }
            catch (JsonException ex)
            {
                MessageBox.Show($"Error al leer los datos: {ex.Message}");
            }
            return respuesta;
        }
    }
}
