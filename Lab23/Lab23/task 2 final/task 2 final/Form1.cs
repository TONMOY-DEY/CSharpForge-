using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace task_2_final
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = "INSERT INTO [dbo].[task 2](name, gender, age, pass) VALUES (@name, @gender, @age, @pass)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@name", name.Text);
                    cmd.Parameters.AddWithValue("@gender", gender.Text);
                    int ageN = Convert.ToInt32(age.Text);
                    cmd.Parameters.AddWithValue("@age", ageN);
                    cmd.Parameters.AddWithValue("@pass", password.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Student Created Successfully!");

                    btnLoad_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = DBConnection.GetConnection();

                con.Open();

                MessageBox.Show("Database Connected Successfully!");

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = "SELECT * FROM [dbo].[task 2]";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = "UPDATE [dbo].[task 2] SET name=@name, gender=@gender, age=@age, pass=@pass ";

                    SqlCommand cmd = new SqlCommand(query, con);

                   
                    cmd.Parameters.AddWithValue("@name", name.Text);
                    cmd.Parameters.AddWithValue("@gender", gender.Text);

                    int ageN = Convert.ToInt32(age.Text);
                    cmd.Parameters.AddWithValue("@age", ageN);

                    cmd.Parameters.AddWithValue("@pass", password.Text);

                    int result = cmd.ExecuteNonQuery();

                 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = "DELETE FROM [dbo].[task 2] WHERE pass=@pass";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@pass", Convert.ToInt32(password.Text));

                    

                    int result = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void password_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
