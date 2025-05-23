using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUIrestaurante
{
    public partial class BorrarPlato : Form
    {
        public BorrarPlato()
        {
            InitializeComponent();
        }

        private void btConsultar_Click(object sender, EventArgs e)
        {
            SqlConnection objConector = DB.conectar("Restaurante");
            if (objConector == null)
            {
                MessageBox.Show("Error de conexión");
            }
            else
            {
                if (!string.IsNullOrEmpty(txtCodigo.Text)) //Si el campo no está vacío
                {
                    string instruccion = "select * from platos " +
                        "where id = " + txtCodigo.Text; //Instrucción SQL para consultar el id del plato
                    SqlDataReader objTabla = DB.consulta(instruccion, objConector);
                    if (objTabla.Read()) //Si se encuentra el plato y hay datos
                    {
                        btBorrar.Visible = true; //Mostrar el botón de Borrar
                        gBDetallesPlato.Visible = true; //Mostrar el grupo de detalles
                        // Mostrar los datos del plato en los campos de texto
                        txtNombre.Text = objTabla[1].ToString();
                        txtValor.Text = objTabla["valor"].ToString();
                        txtCodChef.Text = objTabla[3].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Ese plato no existe");
                        txtCodigo.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Debe ingresar el código del plato");
                }
            }
        }

        private void btRegresar_Click(object sender, EventArgs e)
        {
            Menu objMenu = new Menu();
            objMenu.Show();
            this.Close();
        }

        private void btBorrar_Click(object sender, EventArgs e)
        {
            SqlConnection objConector = DB.conectar("Restaurante");
            if (objConector == null)
            {
                MessageBox.Show("Error de conexión");
            }
            else
            {
                string instruccion = "delete from platos where id = " + txtCodigo.Text;
                int num = DB.operar(instruccion, objConector);
                if (num > 0)
                {
                    MessageBox.Show("Plato borrado");
                    txtCodigo.Clear();
                    txtNombre.Clear();
                    txtValor.Clear();
                    txtCodChef.Clear();
                    gBDetallesPlato.Visible = false;
                    btBorrar.Visible = false;
                }
                else
                {
                    MessageBox.Show("No se pudo borrar el plato, intenta más tarde");
                }
            }
        }
    }
}

