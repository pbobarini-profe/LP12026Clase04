using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LP12026Clase04
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (TextBox1.Text == string.Empty || TextBox2.Text == string.Empty)
                {
                    throw new Exception("No cargo los campos requeridos");
                }
                int cantidad = SqlDataSource2.Insert();
                if (cantidad > 0)
                {
                    Label1.Text = "Registro insertado correctamente";

                }
                else
                {
                    throw new Exception("Error al insertar el registro");
                }
            }
            catch(Exception ex)
            {
                Label1.Text = "Error: " + ex.Message;
            }
            
        }

        protected void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlDataSource3.DataSourceMode = SqlDataSourceMode.DataReader;
            var data = SqlDataSource3.Select(DataSourceSelectArguments.Empty);
            SqlDataReader reader = (SqlDataReader)data;
            if (reader.Read())
            {
                TextBox1.Text = reader["Nombre"].ToString();
                TextBox2.Text = reader["Apellido"].ToString();
                DropDownList1.SelectedValue = reader["idTipoUsuario"].ToString();
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (TextBox1.Text == string.Empty || TextBox2.Text == string.Empty || ListBox1.SelectedItem.Text == string.Empty)
                {
                    throw new Exception("No cargo los campos requeridos");
                }
                int cantidad = SqlDataSource2.Update();
                if (cantidad > 0)
                {
                    Label1.Text = "Registro actualizado correctamente";

                }
                else
                {
                    throw new Exception("Error al actualizar el registro");
                }
            }
            catch (Exception ex)
            {
                Label1.Text = "Error: " + ex.Message;
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (ListBox1.SelectedItem.Text == string.Empty)
                {
                    throw new Exception("No cargo los campos requeridos");
                }
                int cantidad = SqlDataSource2.Delete();
                if (cantidad > 0)
                {
                    Label1.Text = "Registro eliminado correctamente";

                }
                else
                {
                    throw new Exception("Error al eliminar el registro");
                }
            }
            catch (Exception ex)
            {
                Label1.Text = "Error: " + ex.Message;
            }
        }
    }
}