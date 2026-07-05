namespace RandomUserMail
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            _lblAvatar = new Label();
            _lblNombre = new Label();
            _lblMeta = new Label();
            _lblEmail = new Label();
            _btnGenerarPerfil = new Button();
            _btnBandeja = new Button();
            _dataGridBandeja = new DataGridView();
            _panelLectura = new Panel();
            _txtCuerpo = new TextBox();
            _lblRemitenteFecha = new Label();
            _lblAsunto = new Label();
            _lblUsuario = new Label();
            _lblContrasena = new Label();
            label1 = new Label();
            panel1 = new Panel();
            label2 = new Label();
            panel2 = new Panel();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)_dataGridBandeja).BeginInit();
            _panelLectura.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // _lblAvatar
            // 
            _lblAvatar.AutoSize = true;
            _lblAvatar.Location = new Point(20, 20);
            _lblAvatar.Name = "_lblAvatar";
            _lblAvatar.Size = new Size(41, 15);
            _lblAvatar.TabIndex = 0;
            _lblAvatar.Text = "Avatar";
            // 
            // _lblNombre
            // 
            _lblNombre.AutoSize = true;
            _lblNombre.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblNombre.Location = new Point(88, 18);
            _lblNombre.Name = "_lblNombre";
            _lblNombre.Size = new Size(0, 17);
            _lblNombre.TabIndex = 1;
            // 
            // _lblMeta
            // 
            _lblMeta.AutoSize = true;
            _lblMeta.Location = new Point(89, 38);
            _lblMeta.Name = "_lblMeta";
            _lblMeta.Size = new Size(0, 15);
            _lblMeta.TabIndex = 2;
            // 
            // _lblEmail
            // 
            _lblEmail.AutoSize = true;
            _lblEmail.BackColor = Color.LightSkyBlue;
            _lblEmail.Location = new Point(88, 66);
            _lblEmail.Name = "_lblEmail";
            _lblEmail.Size = new Size(0, 15);
            _lblEmail.TabIndex = 3;
            // 
            // _btnGenerarPerfil
            // 
            _btnGenerarPerfil.BackColor = Color.FromArgb(37, 99, 235);
            _btnGenerarPerfil.Cursor = Cursors.Hand;
            _btnGenerarPerfil.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _btnGenerarPerfil.ForeColor = Color.White;
            _btnGenerarPerfil.Location = new Point(20, 97);
            _btnGenerarPerfil.Name = "_btnGenerarPerfil";
            _btnGenerarPerfil.Size = new Size(130, 32);
            _btnGenerarPerfil.TabIndex = 4;
            _btnGenerarPerfil.Text = "Generar Perfil";
            _btnGenerarPerfil.UseVisualStyleBackColor = false;
            // 
            // _btnBandeja
            // 
            _btnBandeja.BackColor = Color.FromArgb(250, 250, 250);
            _btnBandeja.Cursor = Cursors.Hand;
            _btnBandeja.ForeColor = Color.FromArgb(51, 51, 51);
            _btnBandeja.Location = new Point(179, 97);
            _btnBandeja.Name = "_btnBandeja";
            _btnBandeja.Size = new Size(130, 32);
            _btnBandeja.TabIndex = 5;
            _btnBandeja.Text = "Ver Bandeja";
            _btnBandeja.UseVisualStyleBackColor = false;
            // 
            // _dataGridBandeja
            // 
            _dataGridBandeja.AllowUserToAddRows = false;
            _dataGridBandeja.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(250, 250, 250);
            _dataGridBandeja.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            _dataGridBandeja.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dataGridBandeja.BackgroundColor = Color.White;
            _dataGridBandeja.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(90, 90, 90);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            _dataGridBandeja.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            _dataGridBandeja.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _dataGridBandeja.Cursor = Cursors.Hand;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(220, 235, 250);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            _dataGridBandeja.DefaultCellStyle = dataGridViewCellStyle3;
            _dataGridBandeja.EnableHeadersVisualStyles = false;
            _dataGridBandeja.GridColor = Color.FromArgb(230, 230, 230);
            _dataGridBandeja.Location = new Point(20, 160);
            _dataGridBandeja.MultiSelect = false;
            _dataGridBandeja.Name = "_dataGridBandeja";
            _dataGridBandeja.RowHeadersVisible = false;
            _dataGridBandeja.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _dataGridBandeja.Size = new Size(580, 140);
            _dataGridBandeja.TabIndex = 6;
            // 
            // _panelLectura
            // 
            _panelLectura.BackColor = Color.FromArgb(252, 252, 252);
            _panelLectura.BorderStyle = BorderStyle.FixedSingle;
            _panelLectura.Controls.Add(_txtCuerpo);
            _panelLectura.Controls.Add(_lblRemitenteFecha);
            _panelLectura.Controls.Add(_lblAsunto);
            _panelLectura.Location = new Point(20, 320);
            _panelLectura.Name = "_panelLectura";
            _panelLectura.Size = new Size(580, 160);
            _panelLectura.TabIndex = 7;
            // 
            // _txtCuerpo
            // 
            _txtCuerpo.BackColor = Color.FromArgb(252, 252, 252);
            _txtCuerpo.BorderStyle = BorderStyle.None;
            _txtCuerpo.Location = new Point(12, 52);
            _txtCuerpo.Multiline = true;
            _txtCuerpo.Name = "_txtCuerpo";
            _txtCuerpo.ReadOnly = true;
            _txtCuerpo.ScrollBars = ScrollBars.Vertical;
            _txtCuerpo.Size = new Size(556, 46);
            _txtCuerpo.TabIndex = 2;
            // 
            // _lblRemitenteFecha
            // 
            _lblRemitenteFecha.AutoSize = true;
            _lblRemitenteFecha.ForeColor = Color.FromArgb(107, 107, 107);
            _lblRemitenteFecha.Location = new Point(12, 30);
            _lblRemitenteFecha.Name = "_lblRemitenteFecha";
            _lblRemitenteFecha.Size = new Size(0, 15);
            _lblRemitenteFecha.TabIndex = 1;
            // 
            // _lblAsunto
            // 
            _lblAsunto.AutoSize = true;
            _lblAsunto.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _lblAsunto.Location = new Point(12, 10);
            _lblAsunto.Name = "_lblAsunto";
            _lblAsunto.Size = new Size(0, 15);
            _lblAsunto.TabIndex = 0;
            // 
            // _lblUsuario
            // 
            _lblUsuario.AutoSize = true;
            _lblUsuario.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblUsuario.Location = new Point(4, 23);
            _lblUsuario.Name = "_lblUsuario";
            _lblUsuario.Size = new Size(0, 17);
            _lblUsuario.TabIndex = 8;
            // 
            // _lblContrasena
            // 
            _lblContrasena.AutoSize = true;
            _lblContrasena.Location = new Point(5, 23);
            _lblContrasena.Name = "_lblContrasena";
            _lblContrasena.Size = new Size(0, 15);
            _lblContrasena.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaption;
            label1.Location = new Point(20, 142);
            label1.Name = "label1";
            label1.Size = new Size(114, 15);
            label1.TabIndex = 10;
            label1.Text = "Bandeja de entrada";
            // 
            // panel1
            // 
            panel1.Controls.Add(label2);
            panel1.Controls.Add(_lblUsuario);
            panel1.Location = new Point(408, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(172, 48);
            panel1.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(51, 17);
            label2.TabIndex = 13;
            label2.Text = "usuario";
            // 
            // panel2
            // 
            panel2.Controls.Add(label3);
            panel2.Controls.Add(_lblContrasena);
            panel2.Location = new Point(408, 74);
            panel2.Name = "panel2";
            panel2.Size = new Size(172, 48);
            panel2.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(72, 17);
            label3.TabIndex = 14;
            label3.Text = "contraseña";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(624, 521);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(_panelLectura);
            Controls.Add(_dataGridBandeja);
            Controls.Add(_btnBandeja);
            Controls.Add(_btnGenerarPerfil);
            Controls.Add(_lblEmail);
            Controls.Add(_lblMeta);
            Controls.Add(_lblNombre);
            Controls.Add(_lblAvatar);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)_dataGridBandeja).EndInit();
            _panelLectura.ResumeLayout(false);
            _panelLectura.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label _lblAvatar;
        private Label _lblNombre;
        private Label _lblMeta;
        private Label _lblEmail;
        private Button _btnGenerarPerfil;
        private Button _btnBandeja;
        private DataGridView _dataGridBandeja;
        private Panel _panelLectura;
        private Label _lblRemitenteFecha;
        private Label _lblAsunto;
        private TextBox _txtCuerpo;
        private Label _lblUsuario;
        private Label _lblContrasena;
        private Label label1;
        private Panel panel1;
        private Label label2;
        private Panel panel2;
        private Label label3;
    }
}
