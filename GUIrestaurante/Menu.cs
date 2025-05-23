using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUIrestaurante
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void consultarPlatoPorCodigoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConCodPlato objCom = new ConCodPlato();
            objCom.Show();
            this.Hide();
            
        }

        private void nuevoPlatoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Nuevo_Plato objNP = new Nuevo_Plato();
            objNP.Show();
            this.Hide();
        }

        private void salirToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void borrarPlatoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BorrarPlato BorrarP = new BorrarPlato();     
            BorrarP.Show();
            this.Hide();
        }

        private void actualizarDatosDelPlatoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ActualizarPlato objActualizar = new ActualizarPlato();
            objActualizar.Show();
            this.Hide();
        }
    }
}
