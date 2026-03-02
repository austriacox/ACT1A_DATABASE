using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp30
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            //get username and password
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();
            //check if username and password is empty
            if (username == "" || password == "")
            {
                MessageBox.Show("PLEASE ENTER USERNAME AND PASSWORD");
                return;
            }

            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                //to count if 1 or 0
                string query = "SELECT COUNT(*) FROM users WHERE " +
                    "username=@username AND password=@password";
                //create MYSQL command
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //add parameters to prevent sql injection
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                //execute query and get results
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count == 1) {
                    MessageBox.Show("Login Succesful");
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    this.Hide();

                }
                else
                {
                    MessageBox.Show("Invalid username or password");
                }
            }
            catch (Exception ex) 
            {
                //show error message if something goes wrong
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close(); // Close Database Connection
            }
        }
    }
}
