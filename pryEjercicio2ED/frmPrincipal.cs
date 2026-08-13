using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryEjercicio2ED
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        clsMascota objMascota = new clsMascota();

        private void frmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void btnCumplir_Click(object sender, EventArgs e)
        {
            objMascota.Edad = Convert.ToInt32(txtEdad.Text);
            objMascota.CumplirAños();

            txtEdad.Text = objMascota.Edad.ToString();
        }
    }
}
