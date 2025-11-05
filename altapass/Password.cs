using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace altapass
{
    public partial class Password : Form
    {
        public bool bAccesoConcedido;

        public Password()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            string sPasswordIngresada;
            string sPasswordHoy;
            string sSemilla = "h17@3h#_12";

            sPasswordHoy = $"{DateTime.Now.Day.ToString("D2")}{DateTime.Now.Month.ToString("D2")}_cetsis";
            sPasswordIngresada = txtPassword.Text;

            if(Utilidades.getMd5($"{sPasswordIngresada}{sSemilla}") ==  Utilidades.getMd5($"{sPasswordHoy}{sSemilla}"))
            {
                bAccesoConcedido = true;
            }
            else
            {
                bAccesoConcedido = false;
            }

            DialogResult = DialogResult.OK;
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                btnAceptar.PerformClick();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
