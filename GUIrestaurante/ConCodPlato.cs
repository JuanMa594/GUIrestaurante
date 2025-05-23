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
    public partial class ConCodPlato : Form
    {
        public ConCodPlato()
        {
            InitializeComponent();
        }

        private void btConsultar_Click(object sender, EventArgs e)
        {
            SqlConnection objconetor = new SqlConnection(
            "Data Source=DESKTOP-UIQHK0S\\SQLEXPRESS;Initial Catalog=Restaurante;" +
            "Integrated Security=SSPI;");
            try
            {
                objconetor.Open();
                string sql = "Select * from platos where id = "+txCodigo.Text;
                SqlCommand objComando = new SqlCommand(sql, objconetor);
                SqlDataReader objTabla = objComando.ExecuteReader();
                try
                {
                    if (objTabla.Read())
                    {
                        txNombre.Text = objTabla[1].ToString();
                        txValor.Text = objTabla["valor"].ToString();
                        txCodChef.Text = objTabla[3].ToString();
                    }
                    else {
                        MessageBox.Show("Ese plato no exite");
                        txNombre.Clear();
                        txValor.Clear();
                        txCodChef.Clear();
                        txCodigo.Focus();
                    }
                }
                catch (Exception er)
                {
                    MessageBox.Show("Error de operación"+er.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión "+ex.Message);            
            }
        }

        private void btBorrar_Click(object sender, EventArgs e)
        {
            txNombre.Clear();
            txValor.Clear();
            txCodChef.Clear();
            txCodigo.Clear();
            txCodigo.Focus();
        }

        private void btRegresar_Click(object sender, EventArgs e)
        {
            Menu objMenu = new Menu();
            objMenu.Show();
            this.Close();
        }
    }
}
