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
    public partial class Restaurante : Form
    {
        public Restaurante()
        {
            InitializeComponent();
        }

        private void btEnviar_Click(object sender, EventArgs e)
        {
            SqlConnection objConector = DB.conectar("Restaurante"); //Hace la conexión a la base de datos
            if (objConector == null)
            {
                MessageBox.Show("Error de conexión");
            }
            else
            {
                if (string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtClave.Text))
                {
                    MessageBox.Show("Debe ingresar toda la información");
                }
                else
                {
                    string instruccion = "select * from usuarios "+
                        "where usuario = '"+txtUsuario.Text+"'"; //Instrucción SQL para consultar el usuario
                    SqlDataReader objTabla = DB.consulta(instruccion,objConector);
                    if (objTabla.Read())
                    {
                        if (txtClave.Text == objTabla["clave"].ToString())
                        {
                            MessageBox.Show("Hola "+txtUsuario.Text+" bienvenid@");
                            Menu objM = new Menu(); //Se crea un objeto de la clase Menu
                            this.Hide();//Oculta el formulario de login
                            objM.Show();//Muestra el formulario de menu
                        }
                        else
                        {
                            MessageBox.Show("Usuario o clave invalido");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Usuario o clave invalido");
                    }
                }          
            }
            objConector.Close(); //Se cierra la conexión a la base de datos 
        }

        private void pctCerrarSesion_Click(object sender, EventArgs e)
        {
            txtUsuario.Clear();
            txtClave.Clear();
            Application.Exit();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtUsuario.Clear();
            txtClave.Clear();
            txtUsuario.Focus();
        }

        private void btnEnviar_Enter(object sender, EventArgs e)
        {
            btEnviar_Click(sender, e);
        }
    }
}
