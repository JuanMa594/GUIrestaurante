using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GUIrestaurante
{
    public partial class Nuevo_Plato : Form
    {
        public Nuevo_Plato()
        {
            InitializeComponent();
        }

        private void Nuevo_Plato_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'restauranteDataSet.chef' Puede moverla o quitarla según sea necesario.
            this.chefTableAdapter.Fill(this.restauranteDataSet.chef);

        }

        private void btAgregar_Click(object sender, EventArgs e)
        {
            SqlConnection objConector = DB.conectar("Restaurante");
            int cod = Int32.Parse(comboBox1.SelectedValue.ToString());
            string instruccion = "insert into platos values (" +
                txCodigo.Text + ", '" + txNombre.Text +
                "' ," + txValor.Text + ","+
                cod + ")";
            int n = DB.operar(instruccion, objConector);
            if (n > 0)
            {
                MessageBox.Show("Plato agregado");
            }
            else
            {
                MessageBox.Show("No se agrego el plato");
            }
            objConector.Close();
        }

        private void btRegresar_Click(object sender, EventArgs e)
        {
            Menu objMenu = new Menu();
            objMenu.Show();
            this.Close();
        }
    }
}
