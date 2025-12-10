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
    public partial class WebForm5 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string constr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=borrowing;Integrated Security=True";


            SqlConnection con = new SqlConnection(constr);

            con.Open();

            string query = "Select * from  bs";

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
            string constr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=borrowing;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();

                string query = "INSERT INTO bs (id, student_name, book, date_borrowed, date_return) VALUES (@id, @student, @book, @date_borrowed, @date_return)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", TextBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@student", TextBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@book", TextBox3.Text.Trim());
                    cmd.Parameters.AddWithValue("@date_borrowed", DateTime.Parse(TextBox4.Text.Trim())); // if column type = DATE
                    cmd.Parameters.AddWithValue("@date_return", DateTime.Parse(TextBox5.Text.Trim()));   // if column type = DATE

                    cmd.ExecuteNonQuery();
                }
            }


            GridView1.DataBind();
            Button1_Click(sender, e); // Refresh GridView

        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string constr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=borrowing;Integrated Security=True";

            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();

                string query = @"UPDATE bs 
                     SET student_name = @studentName, 
                         book = @book, 
                         date_borrowed = @dateBorrowed, 
                         date_return = @dateReturn 
                     WHERE id = @id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", TextBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@studentName", TextBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@book", TextBox3.Text.Trim());
                    cmd.Parameters.AddWithValue("@dateBorrowed", DateTime.Parse(TextBox4.Text.Trim()));
                    cmd.Parameters.AddWithValue("@dateReturn", DateTime.Parse(TextBox5.Text.Trim()));

                    cmd.ExecuteNonQuery();
                }
            }

            // Refresh GridView
            Button1_Click(sender, e);
        }



        protected void Button4_Click(object sender, EventArgs e)
        {
            string constr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=borrowing;Integrated Security=True";


            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();

                string query = "DELETE FROM bs WHERE id = @id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", TextBox1.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }

            // Refresh GridView
            Button1_Click(sender, e);


            // Refresh GridView by re-fetching data
            Button1_Click(sender, e); // Assuming Button1_Click fetches and binds latest data

        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            string constr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=borrowing;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();

                string query = $"SELECT * FROM bs WHERE student_name = '{TextBox2.Text}'";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
            }


            

        }
    }
}// Assuming this method fetches the latest data

