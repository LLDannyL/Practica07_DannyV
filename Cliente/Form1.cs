using System;
using System.Net.Sockets;
using System.Windows.Forms;
using Protocolo;

namespace Cliente
{
    public partial class FrmValidador : Form
    {
        private TcpClient remoto;
        private NetworkStream flujo;

        public FrmValidador()
        {
            InitializeComponent();
        }

        private void FrmValidador_Load(object sender, EventArgs e)
        {
            try
            {
                remoto = new TcpClient("127.0.0.1", 8080);
                flujo = remoto.GetStream();
            }
            catch (SocketException ex)
            {
                MessageBox.Show(
                    "No se pudo establecer conexión: " + ex.Message,
                    "ERROR");
            }

            panPlaca.Enabled = false;

            chkLunes.Enabled = false;
            chkMartes.Enabled = false;
            chkMiercoles.Enabled = false;
            chkJueves.Enabled = false;
            chkViernes.Enabled = false;
            chkSabado.Enabled = false;
            chkDomingo.Enabled = false;
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contraseña = txtPassword.Text;

            if (usuario == "" || contraseña == "")
            {
                MessageBox.Show(
                    "Se requiere el ingreso de usuario y contraseña",
                    "ADVERTENCIA");
                return;
            }

            Pedido pedido = new Pedido
            {
                Comando = "INGRESO",
                Parametros = new[] { usuario, contraseña }
            };

            Respuesta respuesta =
                Protocolo.Protocolo.HazOperacion(
                    pedido,
                    flujo);

            if (respuesta == null)
            {
                MessageBox.Show("Hubo un error", "ERROR");
                return;
            }

            if (respuesta.Estado == "OK" &&
                respuesta.Mensaje == "ACCESO_CONCEDIDO")
            {
                panPlaca.Enabled = true;
                panLogin.Enabled = false;

                MessageBox.Show(
                    "Acceso concedido",
                    "INFORMACIÓN");

                txtModelo.Focus();
            }
            else
            {
                MessageBox.Show(
                    "No se pudo ingresar, revise credenciales",
                    "ERROR");

                txtUsuario.Focus();
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            string modelo = txtModelo.Text;
            string marca = txtMarca.Text;
            string placa = txtPlaca.Text;

            Pedido pedido = new Pedido
            {
                Comando = "CALCULO",
                Parametros = new[]
                {
                    modelo,
                    marca,
                    placa
                }
            };

            Respuesta respuesta =
                Protocolo.Protocolo.HazOperacion(
                    pedido,
                    flujo);

            if (respuesta == null)
            {
                MessageBox.Show("Hubo un error", "ERROR");
                return;
            }

            if (respuesta.Estado == "NOK")
            {
                MessageBox.Show(
                    respuesta.Mensaje,
                    "ERROR");

                chkLunes.Checked = false;
                chkMartes.Checked = false;
                chkMiercoles.Checked = false;
                chkJueves.Checked = false;
                chkViernes.Checked = false;

                return;
            }

            string[] partes =
                respuesta.Mensaje.Split(' ');

            byte resultado =
                Convert.ToByte(partes[1]);

            chkLunes.Checked = false;
            chkMartes.Checked = false;
            chkMiercoles.Checked = false;
            chkJueves.Checked = false;
            chkViernes.Checked = false;

            switch (resultado)
            {
                case 0b00100000:
                    chkLunes.Checked = true;
                    break;

                case 0b00010000:
                    chkMartes.Checked = true;
                    break;

                case 0b00001000:
                    chkMiercoles.Checked = true;
                    break;

                case 0b00000100:
                    chkJueves.Checked = true;
                    break;

                case 0b00000010:
                    chkViernes.Checked = true;
                    break;
            }
        }

        private void btnNumConsultas_Click(object sender, EventArgs e)
        {
            Pedido pedido = new Pedido
            {
                Comando = "CONTADOR",
                Parametros = new[] { "hola" }
            };

            Respuesta respuesta =
                Protocolo.Protocolo.HazOperacion(
                    pedido,
                    flujo);

            if (respuesta == null)
            {
                MessageBox.Show(
                    "Hubo un error",
                    "ERROR");
                return;
            }

            if (respuesta.Estado == "OK")
            {
                MessageBox.Show(
                    "El número de consultas es: "
                    + respuesta.Mensaje,
                    "INFORMACIÓN");
            }
            else
            {
                MessageBox.Show(
                    respuesta.Mensaje,
                    "ERROR");
            }
        }

        private void FrmValidador_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            if (flujo != null)
                flujo.Close();

            if (remoto != null)
                remoto.Close();
        }
    }
}