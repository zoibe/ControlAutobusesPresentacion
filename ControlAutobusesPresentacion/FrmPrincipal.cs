using System;
using System.Drawing;
using System.Windows.Forms;

namespace ControlAutobusesPresentacion
{
    public class FrmPrincipal : Form
    {
        private string usuario;
        private string rol;

        
        private Button btnChoferes;
        private Button btnAutobuses;
        private Button btnRutas;
        private Button btnAsignaciones;
        private Button btnVolverLogin;

        
        public FrmPrincipal(string usuario, string rol)
        {
            this.usuario = usuario;
            this.rol = rol ?? "Usuario";
            InitializeComponent();
            ConfigurarRoles();
        }

        
        public FrmPrincipal() : this("Usuario", "Usuario") { }

        private void InitializeComponent()
        {
            Color azul = Color.FromArgb(33, 97, 140);
            Font fBoton = new Font("Segoe UI", 10, FontStyle.Bold);

            
            this.Text = "Sistema de Control de Autobuses";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(400, 350);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            
            btnChoferes = new Button
            {
                Text = "Choferes",
                Font = fBoton,
                BackColor = azul,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(150, 40),
                Location = new Point(120, 30)
            };
            btnChoferes.FlatAppearance.BorderSize = 0;
            btnChoferes.Click += BtnChoferes_Click;

            
            btnAutobuses = new Button
            {
                Text = "Autobuses",
                Font = fBoton,
                BackColor = azul,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(150, 40),
                Location = new Point(120, 80)
            };
            btnAutobuses.FlatAppearance.BorderSize = 0;
            btnAutobuses.Click += BtnAutobuses_Click;

            
            btnRutas = new Button
            {
                Text = "Rutas",
                Font = fBoton,
                BackColor = azul,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(150, 40),
                Location = new Point(120, 130)
            };
            btnRutas.FlatAppearance.BorderSize = 0;
            btnRutas.Click += BtnRutas_Click;

            
            btnAsignaciones = new Button
            {
                Text = "Asignaciones",
                Font = fBoton,
                BackColor = azul,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(150, 40),
                Location = new Point(120, 180)
            };
            btnAsignaciones.FlatAppearance.BorderSize = 0;
            btnAsignaciones.Click += BtnAsignaciones_Click;

            
            btnVolverLogin = new Button
            {
                Text = "Cerrar Sesión",
                Font = fBoton,
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(150, 40),
                Location = new Point(120, 240)
            };
            btnVolverLogin.FlatAppearance.BorderSize = 0;
            btnVolverLogin.Click += BtnVolverLogin_Click;

            
            Controls.AddRange(new Control[] { btnChoferes, btnAutobuses, btnRutas, btnAsignaciones, btnVolverLogin });

            
            this.FormClosing += FrmPrincipal_FormClosing;
        }

        
        private void ConfigurarRoles()
        {
            if (rol.Equals("Usuario", StringComparison.OrdinalIgnoreCase))
            {
                btnChoferes.Visible = false;
                btnAutobuses.Visible = false;
                btnRutas.Visible = false;
                btnAsignaciones.Visible = true;
            }
            else
            {
                btnChoferes.Visible = true;
                btnAutobuses.Visible = true;
                btnRutas.Visible = true;
                btnAsignaciones.Visible = true;
            }
        }

        
        private void BtnChoferes_Click(object sender, EventArgs e)
        {
            FrmChoferes frm = new FrmChoferes(this, usuario);
            frm.Show();
            this.Hide();
        }

        private void BtnAutobuses_Click(object sender, EventArgs e)
        {
            FrmAutobuses frm = new FrmAutobuses(this, usuario);
            frm.Show();
            this.Hide();
        }

        private void BtnRutas_Click(object sender, EventArgs e)
        {
            FrmRutas frm = new FrmRutas(this, usuario);
            frm.Show();
            this.Hide();
        }

        private void BtnAsignaciones_Click(object sender, EventArgs e)
        {
            FrmAsignaciones frm = new FrmAsignaciones(this, usuario);
            frm.Show();
            this.Hide();
        }

        private void BtnVolverLogin_Click(object sender, EventArgs e)
        {
            FrmLogin login = new FrmLogin();
            login.Show();
            this.Hide();
        }

        private void FrmPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}

