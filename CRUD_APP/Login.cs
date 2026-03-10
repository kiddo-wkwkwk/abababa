using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_APP
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //get username and password form textboxes
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();  
            //check if username or password is empty
            if (username == "" || password == "")
            {
                MessageBox.Show("Please Enter Username and Password");
                return; // stop login process

            }
            //create database connection
            DBConnect db = new DBConnect();

            try
            {
                //open database
                db.Open();
                string query = "SELECT COUNT(*) FROM users WHERE username=@username AND password=@password ";
                //Create MySQL Query
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                // addd parameters to prevent sql injection
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                //execute query and get results number
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Dispose(); // release command resources

                if (count == 1)
                {
                    MessageBox.Show("Login Successful");
                    //Open Dashboard
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }


            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();
            }


        }
    }
}
