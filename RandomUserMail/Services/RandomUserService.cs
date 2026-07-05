using RandomUserMail.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RandomUserMail.Services
{
    internal class RandomUserService
    {
        public async Task<RespuestaUsuarios?> ObtenerDatosAsync()
        {
            RespuestaUsuarios? respuestaUsuarios = null;

            string url = "https://randomuser.me/api/";
            using HttpClient client = new HttpClient();

            try
            {
                string json = await client.GetStringAsync(url);
                respuestaUsuarios = JsonSerializer.Deserialize<RespuestaUsuarios>(json);
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Error de red: {ex.Message}");
            }
            catch (JsonException ex)
            {
                MessageBox.Show($"Error al leer los datos: {ex.Message}");
            }

            return respuestaUsuarios;
        }
    }
}
