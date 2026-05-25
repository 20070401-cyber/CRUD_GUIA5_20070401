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


namespace Guia5_marce20070401
{
    public partial class Form4 : Form
    {
        private SqlConnection conn;
        private SqlCommand insert1;
        private string sCn;


        public Form4()
        {
            InitializeComponent();
            conexion cn = new conexion();
            cn.conec();
            sCn = cn.cadena;
            conn = new SqlConnection(sCn);
        }


        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();

                string insertLibro = "INSERT INTO LIBROS(NombreLibro) " +
                                     "VALUES(@nombreLibro)";
                insert1 = new SqlCommand(insertLibro, conn);
                insert1.Parameters.Add(
                new SqlParameter("@nombreLibro", SqlDbType.VarChar));
                insert1.Parameters["@nombreLibro"].Value = txtLibro.Text;
                insert1.ExecuteNonQuery();
                txtLibro.Clear();

                MessageBox.Show("Registro ingresado...");

                conn.Close();
            }
            catch
            {
                MessageBox.Show("Error");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtLibro.Clear();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Form1 formu1 = new Form1();
            formu1.Show();
            this.Hide();
        }
    }
}
