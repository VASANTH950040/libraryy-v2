using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class WebForm3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string constr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=boooks;Integrated Security=True";


            SqlConnection con = new SqlConnection(constr);

            con.Open();

            string query = "Select * from boks";

            SqlCommand cmd = new SqlCommand(query, con);

            SqlDataAdapter ad = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();

            ad.Fill(ds);

            GridView1.DataSource = ds.Tables[0];

            con.Close();
            GridView1.DataBind();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            String constr = "Data source=(localdb)\\MSSQLLocalDB;initial catalog=boooks;integrated security=true;trustservercertificate=true";
            SqlConnection con = new SqlConnection(constr);
            con.Open();

            string query = $"insert into boks values({TextBox1.Text},'{TextBox2.Text}','{TextBox3.Text}','{TextBox4.Text}')";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            con.Close();
            GridView1.DataBind();
            Button1_Click(sender, e);
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string constr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=boooks;Integrated Security=True";

            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();

                // Update book details using ID
                string query = "UPDATE boks SET book_name = @book_name, author = @author, publisher = @publisher WHERE id = @id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", TextBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@book_name", TextBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@author", TextBox3.Text.Trim());
                    cmd.Parameters.AddWithValue("@publisher", TextBox4.Text.Trim());

                    cmd.ExecuteNonQuery();
                }
            }

            // Refresh GridView
            Button1_Click(sender, e);
        }// Make sure Button1_Click fetches fresh data from the database

        protected void Button4_Click(object sender, EventArgs e)
        {

            string constr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=boooks;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                string query = "DELETE FROM boks WHERE id = @id";  // Corrected here

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", TextBox1.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
                Button1_Click(sender, e);
            }

        }
        

            // Refresh GridView
         
        protected void Button5_Click(object sender, EventArgs e)
        {
            string constr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=boooks;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection con = new SqlConnection(constr);
            con.Open();

            string query = $"SELECT * FROM boks WHERE id = {TextBox1.Text}";

            SqlCommand cmd = new SqlCommand(query, con);


            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            GridView1.DataSource = dt;
            GridView1.DataBind();

            con.Close();
        }
    }
    }
