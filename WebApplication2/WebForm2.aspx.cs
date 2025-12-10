using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        private SqlConnection con;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string constr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=student;Integrated Security=True";


            SqlConnection con = new SqlConnection(constr);

            con.Open();

            string query = "Select * from stu";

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
            String constr = "Data source=(localdb)\\MSSQLLocalDB;initial catalog=student;integrated security=true;trustservercertificate=true";
            SqlConnection con = new SqlConnection(constr);
            con.Open();

            string query = $"insert into stu values('{TextBox1.Text}',{TextBox2.Text},{TextBox3.Text},'{TextBox4.Text}')";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
            con.Close();
            GridView1.DataBind();
            Button1_Click(sender, e);
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string constr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=student;Integrated Security=True";

            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();

                // Include 'department' in the update
                string query = "UPDATE stu SET name = @name, id = @id, department = @department WHERE rollno = @rollno";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@name", TextBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", TextBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@department", TextBox4.Text.Trim());
                    cmd.Parameters.AddWithValue("@rollno", TextBox3.Text.Trim());

                    cmd.ExecuteNonQuery();
                }
            }

            // Refresh GridView by re-fetching data
            Button1_Click(sender, e);// Make sure Button1_Click fetches fresh data from DB
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            string constr = "Data source=(localdb)\\MSSQLLocalDB;initial catalog=student;integrated security=True;trustservercertificate=true";

            SqlConnection con = new SqlConnection(constr);

            con.Open();

            string query = $"delete stu where name='{TextBox1.Text}'";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.ExecuteNonQuery();

            con.Close();
            GridView1.DataBind();
            Button1_Click(sender, e);
        }

        protected void Button5_Click(object sender, EventArgs e)
        {

            string constr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=student;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection con = new SqlConnection(constr);
            con.Open();

            string query = $"SELECT * FROM stu WHERE name = '{TextBox1.Text}'";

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
