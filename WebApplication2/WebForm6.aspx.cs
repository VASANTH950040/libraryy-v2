using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class WebForm6 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string username = TextBox1.Text.Trim();
            string password = TextBox2.Text.Trim();

            string constr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=login;Integrated Security=True";

            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM lg WHERE Username=@username AND Password=@password";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        // Login success → go to WebForm1
                        Response.Redirect("WebForm1.aspx");
                    }
                    else
                    {
                        // Wrong login
                        Response.Write("<script>alert('Invalid Username or Password');</script>");
                    }





                }
            }
        }
    }
}

