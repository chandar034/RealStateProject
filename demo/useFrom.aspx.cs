using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Security.AccessControl;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace demo
{

    public partial class useFrom : System.Web.UI.Page
    {
        string mysqlcon = "server=127.0.0.1; user=root; database=new_property; password=";

        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnSave_Click1(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(mysqlcon))
            {
                conn.Open();

                string Name = name.Text.Trim();
                string Password = pass.Text.Trim();
                string role = ddlRole.Text.Trim();
                string Status = ddlstatus.Text.Trim();

                // 1. Validation check
                if (string.IsNullOrEmpty(Name))
                {
                    Response.Write("<script>alert('Username cannot be empty');</script>");
                    return;
                }

                // 2. Check if username already exists
                string checkQuery = "SELECT COUNT(*) FROM users WHERE username = @username";
                MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@username", Name);

                int userExists = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (userExists > 0)
                {
                    Response.Write("<script>alert('Username already exists!');</script>");
                    return;
                }

                // 3. Insert if unique
                string query = @"INSERT INTO users (username, PASSWORD, role_id, STATUS) 
                        VALUES (@username, @Password, @role_id, @Status)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", Name);
                cmd.Parameters.AddWithValue("@Password", Password);
                cmd.Parameters.AddWithValue("@role_id", role);
                cmd.Parameters.AddWithValue("@Status", Status);

                cmd.ExecuteNonQuery();
                conn.Close();

                Response.Write("<script>alert('User inserted successfully!');</script>");
            }
        }

    }  //Response.Write("<script>alert('wellcome')</script>");
}