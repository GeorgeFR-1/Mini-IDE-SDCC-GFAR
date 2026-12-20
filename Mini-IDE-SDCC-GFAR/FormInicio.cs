using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mini_IDE_SDCC_GFAR
{
    public partial class FormInicio : Form
    {
        public FormInicio()
        {
            InitializeComponent();
            lblTitulo.Text = "Mini IDE SDCC";
            lblEmpresa.Text = "GFAR";
            lblVersion.Text = "Versión 1.0";
            lblSubTitulo.Text = "Entorno de desarrollo para PIC · UNAJ";
        }
        private int progreso = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            progreso += 2;
            pnlProgreso.Width = (int)(pnlFondo.Width * (progreso / 100.0));

            if (progreso >= 100)
            {
                timer1.Stop();
                this.Close();
            }
        }
    }
}
