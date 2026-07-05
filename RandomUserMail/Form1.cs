using RandomUserMail.Models;
using RandomUserMail.Services;
using System.Windows.Forms;

namespace RandomUserMail
{
    public partial class Form1 : Form
    {
        private readonly RandomUserService _randomUserService;
        private readonly TempMailService _tempMailService;
        private string? _sidToken;
        private string? _email;
        public Form1()
        {
            InitializeComponent();
            CrearAvatar();
            CrearGrid();
            _randomUserService = new RandomUserService();
            _tempMailService = new TempMailService();
            _sidToken = null;
            _email = null;
            _btnBandeja.Enabled = false;
            _dataGridBandeja.CellClick += AbrirMensaje;

            _lblEmail.Click += CopiarEtiqueta;
            _lblNombre.Click += CopiarEtiqueta;
            _lblUsuario.Click += CopiarEtiqueta;
            _lblContrasena.Click += CopiarEtiqueta;

            _btnGenerarPerfil.Click += ObtenerDatosUsuario;
            _btnBandeja.Click += VerBandeja;
        }

        private void CrearAvatar()
        {
            _lblAvatar.AutoSize = false;             
            _lblAvatar.Size = new Size(56, 56);
            _lblAvatar.BackColor = Color.FromArgb(238, 237, 254);
            _lblAvatar.ForeColor = Color.FromArgb(38, 33, 92);
            _lblAvatar.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            _lblAvatar.TextAlign = ContentAlignment.MiddleCenter;
            _lblAvatar.Text = "MR";

            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, _lblAvatar.Width, _lblAvatar.Height);
            _lblAvatar.Region = new Region(path);
        }
        private void CrearGrid()
        {
            _dataGridBandeja.Columns.Add("De", "De");
            _dataGridBandeja.Columns.Add("Asunto", "Asunto");
            _dataGridBandeja.Columns.Add("Fecha", "Fecha");
            _dataGridBandeja.Columns.Add("MailId", "MailId");

            _dataGridBandeja.Columns["MailId"].Visible = false;
            _dataGridBandeja.ReadOnly = true;
            _dataGridBandeja.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private async void ObtenerDatosUsuario(object sender, EventArgs e)
        {
            RespuestaUsuarios? usuarioRespuesta = await _randomUserService.ObtenerDatosAsync();

            if (usuarioRespuesta == null || usuarioRespuesta.Results == null || usuarioRespuesta.Results.Count == 0)
            {
                MessageBox.Show("No se pudo generar el usuario");
            }
            else
            {
                Usuario usuario = usuarioRespuesta.Results[0];
                string nombre = usuario.Name.First;
                string apellido = usuario.Name.Last;
                _lblNombre.Text = $"{nombre} {apellido}";
                _lblMeta.Text = $"{usuario.Gender} · {usuario.Location.Country}";
                _lblUsuario.Text = usuario.Login.UserName;
                _lblContrasena.Text = usuario.Login.Password;
                _lblAvatar.Text = $"{nombre[0]}{apellido[0]}".ToUpper();
                await GenerarEmailAsync();
            }
        }
        private async void CopiarEtiqueta(object sender, EventArgs e)
        {
            Label etiqueta = (Label)sender;

            if ((string)etiqueta.Tag != "copiando")
            {
                etiqueta.Tag = "copiando";
                string textoOriginal = etiqueta.Text;

                Clipboard.SetText(textoOriginal);
                etiqueta.Text = "¡Copiado!";

                await Task.Delay(5000);

                etiqueta.Text = textoOriginal;
                etiqueta.Tag = null;
            }
        }
        private async Task GenerarEmailAsync()
        {
            RespuestaDireccion? respuesta = await _tempMailService.GenerarDireccionAsync();
            if (respuesta == null)
            {
                MessageBox.Show("No se pudo generar el email");
                _lblEmail.Text = "ERROR: No se pudo generar el email";
                _btnBandeja.Enabled = false;
            }
            else
            {
                _sidToken = respuesta.SidToken;
                _email = respuesta.EmailAddress;
                _lblEmail.Text = respuesta.EmailAddress;
                _btnBandeja.Enabled = true;
                
            }
        }
        private async void VerBandeja(object sender, EventArgs e)
        {
            RespuestaListaMensajes? respuesta = await _tempMailService.ListarMensajesAsync(_sidToken);
            if (respuesta == null)
                MessageBox.Show("No se pudo acceder a la bandeja del email");
            else
            {
                _sidToken = respuesta.SidToken;  

                _dataGridBandeja.Rows.Clear();
                for (int i = 0; i < respuesta.Mensajes.Count; i++)
                {
                    MensajeResumen mensaje = respuesta.Mensajes[i];
                    _dataGridBandeja.Rows.Add(mensaje.MailFrom, mensaje.MailSubject, mensaje.MailDate, mensaje.MailId);
                }
            }
        }

        private async void AbrirMensaje(object sender, DataGridViewCellEventArgs e)
        {
            int filaSeleccionada = e.RowIndex;

            if (filaSeleccionada >= 0)
            {
                int mailId = (int)_dataGridBandeja.Rows[filaSeleccionada].Cells["MailId"].Value;

                MensajeCompleto? mensaje = await _tempMailService.LeerMensajeAsync(mailId, _sidToken);

                if (mensaje == null)
                {
                    MessageBox.Show("No se pudo acceder al mensaje");
                }
                else
                {
                    _lblAsunto.Text = mensaje.MailSubject;
                    _lblRemitenteFecha.Text = $"De: {mensaje.MailFrom} · {mensaje.MailDate}";
                    _txtCuerpo.Text = mensaje.MailBody;
                    _panelLectura.Visible = true;
                }
            }
        }

    }
}
