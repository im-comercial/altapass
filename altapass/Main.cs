using MySql.Data.MySqlClient;
using System;
using System.Linq;
using System.Windows.Forms;
using Dapper;
using System.Text;

namespace altapass
{
    public partial class Main : Form
    {
        string CadenaConexion = "";
        string CadenaConexion2 = "";
        int iTabOriginal = 0;

        public Main()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (validar())
            {
                generarUsuario();
            }

        }

        private bool validar()
        {
            if (cbSemilla.Text == "")
            {
                MessageBox.Show("Por favor seleccione una semilla para continuar");
                return false;
            }
            else
            {
                return true;
            }
        }

        public void generarUsuario()
        {
            CadenaConexion = "Server=" + txtServer.Text + "; Database=" + cbBases.Text + "; Uid=" + txtUser.Text + "; Pwd=" + txtPass.Text + ";";
            CadenaConexion2 = "Server=sistec01.dnsalias.com; Uid=" + txtUser.Text + "; Pwd=" + txtPass.Text + ";";

            string usuarioFinal = string.Empty;

            if (cbBases.Text.Length > 14)
            {
                usuarioFinal = cbBases.Text.Substring(0, 14);
            }
            else
            {
                usuarioFinal = cbBases.Text;
            }

            try
            {
                using (var db = new MySqlConnection(CadenaConexion))
                {
                    AgregarLineaLog("Creando usuario...");
                    var sql = "CREATE USER 'U_" + usuarioFinal + "'@'%' IDENTIFIED BY '" + Utilidades.getMd5(Invertir("U_" + usuarioFinal + getSemilla(cbSemilla.SelectedIndex))) + "'";
                    var resultado = db.Execute(sql);

                    AgregarLineaLog("OK");
                    AgregarLineaLog("Otorgando permisos...");

                    var sql2 = "";

                    if (chkGlobales.Checked)
                    {
                        sql2 += "GRANT ALL PRIVILEGES ON *.* TO  'U_" + usuarioFinal + "'@'%';";
                    }

                    sql2 +=     "GRANT ALL PRIVILEGES ON " + cbBases.Text + ".* TO 'U_" + usuarioFinal + "'@'%';" +
                                "GRANT SUPER ON *.* TO 'U_" + usuarioFinal + "'@'%';" +
                                "GRANT ALL PRIVILEGES ON syn_central.* TO 'U_" + usuarioFinal + "'@'%';" +
                                "GRANT ALL PRIVILEGES ON afip_base.* TO 'U_" + usuarioFinal + "'@'%';" +
                                "FLUSH PRIVILEGES;";

                    var resultado2 = db.Execute(sql2);

                    AgregarLineaLog("OK");
                    AgregarLineaLog("Actualizando semilla en la base de datos...");

                    var sql3 = "UPDATE syn_central.empresa SET seed = " + (cbSemilla.SelectedIndex) + " WHERE schema_name = '" + cbBases.Text + "';";

                    var resultado3 = db.Execute(sql3);

                    AgregarLineaLog("OK");
                    AgregarLineaLog("Verificando permisos...");

                    var sql4 = "SHOW GRANTS FOR 'U_" + usuarioFinal + "'@'%';";
                    var resultado4 = db.Query<string>(sql4).ToList();

                    foreach (string cadena in resultado4)
                    {
                        AgregarLineaLog($"{cadena} OK");
                    }
                }
            }

            catch (Exception ex)
            {
                using (var db = new MySqlConnection(CadenaConexion))
                {
                    AgregarLineaLog($"Error: {ex.Message}");
                    
                    AgregarLineaLog("Eliminando usuario...");
                    var sql = "DROP USER 'U_" + usuarioFinal + "'@'%'";
                    var resultado = db.Execute(sql);                    
                    AgregarLineaLog("OK");
                }
            }

            if (txtServer.Text != "sistec01.dnsalias.com" && txtServer.Text != "localhost")
            {
                try
                {
                    using (var db2 = new MySqlConnection(CadenaConexion2))
                    {
                        AgregarLineaLog("Actualizando semilla en la base de datos...");
                        var sql5 = "UPDATE syn_central.empresa SET seed = " + (cbSemilla.SelectedIndex + 1) + " WHERE schema_name = '" + cbBases.Text + "';";
                        var resultado5 = db2.Execute(sql5);

                        AgregarLineaLog("OK");
                    }
                }
                catch (Exception ex)
                {
                    AgregarLineaLog("No se pudo actualizar la semilla en Sistec01: " + ex.Message);
                }
            }
        }

        private void Main_Load(object sender, EventArgs e)
        {

        }

        public void conectar()
        {
            CadenaConexion = "Server=" + txtServer.Text + "; Port=" + txtPuerto.Text + "; Uid=" + txtUser.Text + "; Pwd=" + txtPass.Text + ";";
            AgregarLineaLog("Cargando Bases de datos...");
            
            try
            {
                using (var db = new MySqlConnection(CadenaConexion))
                {
                    var sql = "SHOW DATABASES";
                    var bases = db.Query<string>(sql).ToList();
                    cbBases.DataSource = bases;
                    AgregarLineaLog("OK");
                    cbBases.Enabled = true;
                    cbSemilla.Enabled = true;
                    btnAceptar.Enabled = true;
                    btnEstructura.Enabled = true;
                    btnConectar.Enabled = false;
                }
            }
            catch(Exception ex)
            {
                AgregarLineaLog($"Falló: {ex.Message}");
                MessageBox.Show("No se puede conectar con la base de datos. Revise el log para obtener mas detalles.");
            }
            btnAceptar.Focus();
        }

        public static string Invertir(string cadena)
        {
            char[] cadenaComoCaracteres = cadena.ToCharArray();
            Array.Reverse(cadenaComoCaracteres);
            return new string(cadenaComoCaracteres);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            conectar();
        }

        private void txtServer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                conectar();
            }
        }

        private void txtUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                conectar();
            }
        }

        private void txtPass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                conectar();
            }
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            cbBases.DataSource = null;
            AgregarLineaLog("DESCONECTADO");
            cbBases.Enabled = false;
            btnAceptar.Enabled = false;
            btnConectar.Enabled = true;
            cbSemilla.Enabled = false;
            btnEstructura.Enabled = false;
        }

        public string getSemilla(int index)
        {
            string semilla = string.Empty;
            switch (index - 1)
            {
                case 0: semilla = "chihuahua"; break;
                case 1: semilla = "manzana"; break;
                case 2: semilla = "alavivoravivoradelamar"; break;
                case 3: semilla = "chinwenwencha"; break;
                case 4: semilla = "chapulinanaranjado"; break;
                case 5: semilla = "mojojojo"; break;
                case 6: semilla = "elamoresmasfuerte"; break;
                case 7: semilla = "aaaiiiiiiuuudaaaa"; break;
                case 8: semilla = "laguerradelasgalaxias"; break;
                case 9: semilla = "noquisieramatarteperosimeobligas"; break;
            }
            return semilla;
        }        

        private void btnEstructura_Click_1(object sender, EventArgs e)
        {
            CadenaConexion = "Server=" + txtServer.Text + "; Database=" + cbBases.Text + "; Uid=" + txtUser.Text + "; Pwd=" + txtPass.Text + ";";

            if (cbBases.Text != "")
            {
                try
                {
                    using (var db = new MySqlConnection(CadenaConexion))
                    {
                        AgregarLineaLog($"Habilitando actualizacion de estructura en la base {cbBases.Text}...");
                        var sql = "UPDATE " + cbBases.Text + ".config SET permitir_actualizar_base = 'S';";
                        var resultado = db.Execute(sql);

                        MessageBox.Show("Ahora se permite la actualizacion de la estructura");
                        AgregarLineaLog("OK");
                    }
                }
                catch (Exception ex)
                {
                    AgregarLineaLog($"Error: {ex.Message}");
                    MessageBox.Show("No se pudo habilitar la actualización de estructura en la base de datos. Por favor revise el log para ver detalles.");
                }
            }
            else
            {
                MessageBox.Show("Por favor seleccione una base de datos para continuar");
            }
        }

        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (tabControl1.SelectedIndex == 1)
            {
                Password vPassword = new Password();

                DialogResult drPassword = vPassword.ShowDialog();

                if (drPassword == DialogResult.OK)
                {
                    if (vPassword.bAccesoConcedido == true)
                    {
                        iTabOriginal = 1;
                        txtUsuarioPrueba.Text = "";
                        txtDetalleSimulador.Text = "";
                        cbxSemillaSimulador.SelectedIndex = 0;
                        rbUsuario.Checked = true;
                    }
                    else 
                    { 
                        tabControl1.SelectedIndex = iTabOriginal;
                        MessageBox.Show("La clave ingresada no es correcta");
                    }
                }
                else
                {
                    tabControl1.SelectedIndex = iTabOriginal;
                }
            }
            else
            {
                iTabOriginal = tabControl1.SelectedIndex;
            }
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            string usuarioFinal = "";

            if (cbxSemillaSimulador.SelectedIndex != 0)
            {
                if(rbBase.Checked)
                {
                    if (txtUsuarioPrueba.Text.Length > 14)
                    {
                        usuarioFinal = "U_" + txtUsuarioPrueba.Text.Substring(0, 14);
                    }
                    else
                    {
                        usuarioFinal = "U_" + txtUsuarioPrueba.Text;
                    }
                }
                else
                {
                    usuarioFinal = txtUsuarioPrueba.Text;
                }

                string sGenerada = Utilidades.getMd5(Invertir($"{usuarioFinal}{getSemilla(cbxSemillaSimulador.SelectedIndex)}"));

                AgregarLineaLogSimulador($"Usuario: {usuarioFinal} - Password Generada: {sGenerada}");
            }
            else
            {
                MessageBox.Show("Debe seleccionar una semilla");
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 1)
            {
                txtUsuarioPrueba.Focus();
            }
        }

        private void cbxSemillaSimulador_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                btnGenerar.PerformClick();
            }
        }

        private void chkSemillaPacking_CheckedChanged(object sender, EventArgs e)
        {
            if(chkSemillaPacking.Checked)
            {
                cbSemilla.Enabled = false;
                cbSemilla.SelectedIndex = Utilidades.CalcularSemillaPacking(cbBases.Text) % 10 + 1;
            }
            else
            {
                cbSemilla.Enabled = true;
                cbSemilla.SelectedIndex = 0;
            }
        }

        private void cbBases_TextChanged(object sender, EventArgs e)
        {
            chkSemillaPacking.Checked = false;
        }

        private void AgregarLineaLog(string linea)
        {
            string nuevaLinea = Environment.NewLine;
            string lineaAgregar = $"[{ DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")}]: {linea}";

            txtDetalle.AppendText($"{lineaAgregar}{nuevaLinea}");

            txtDetalle.SelectionStart = txtDetalle.TextLength;
            txtDetalle.ScrollToCaret();
            txtDetalle.Refresh();
        }

        private void AgregarLineaLogSimulador(string linea)
        {
            string nuevaLinea = Environment.NewLine;
            string lineaAgregar = $"[{ DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")}]: {linea}";

            txtDetalleSimulador.AppendText($"{lineaAgregar}{nuevaLinea}");

            txtDetalleSimulador.SelectionStart = txtDetalleSimulador.TextLength;
            txtDetalleSimulador.ScrollToCaret();
            txtDetalleSimulador.Refresh();
        }

        private void rbUsuario_CheckedChanged(object sender, EventArgs e)
        {
            if (rbUsuario.Checked)
            {
                lbTipoPrueba.Text = "Usuario de prueba";
                AgregarLineaLogSimulador("Tipo de prueba seleccionado: Usuario");
            }
        }

        private void rbBase_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBase.Checked)
            {
                lbTipoPrueba.Text = "Base de prueba";
                AgregarLineaLogSimulador("Tipo de prueba seleccionado: Base de datos");
            }
        }
    }
}
