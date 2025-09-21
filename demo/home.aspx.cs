using MySql.Data.MySqlClient;
using System;
using System.Web;
using System.Web.UI;

namespace demo
{
    public partial class home : System.Web.UI.Page
    {
        string mysqlcon = "server=127.0.0.1;user=root;password=;database=new_property";

        protected void Page_Load(object sender, EventArgs e)
        {
            
             
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string name = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(password))
            {
                Response.Write("<script>alert('Please enter username and password.');</script>");
                return;
            }

            using (MySqlConnection con = new MySqlConnection(mysqlcon))
            {
                con.Open();

                string query = "SELECT * FROM users WHERE username = @username AND password = @password";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@username", name);
                cmd.Parameters.AddWithValue("@password", password);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int userID = reader.GetInt32("userID");
                        int roleID = reader.GetInt32("role_id");
                        string username = reader.GetString("username");
                        int status = reader.GetInt32("status");

                        if (status == 1)
                        {
                            // Set Session
                            Session["username"] = username;
                            Session["roleID"] = roleID;

                            // Redirect based on role
                            if (roleID == 1) // Admin
                            {
                                Response.Redirect("index.aspx", false);
                                Context.ApplicationInstance.CompleteRequest();
                            }
                            else if (roleID == 2) // Customer
                            {
                                Response.Redirect("customer.aspx", false);
                                Context.ApplicationInstance.CompleteRequest();
                            }
                            else
                            {
                                Response.Write("<script>alert('Role ID is not defined.');</script>");
                                return;
                            }
                        }
                        else
                        {
                            Response.Write("<script>alert('Your account is not active.');</script>");
                        }
                    }
                    else
                    {
                        Response.Write("<script>alert('Please enter correct username or password.');</script>");
                    }
                }
            }
        }
    }
}
