using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Web.UI.WebControls;

namespace demo
{
    public partial class user : System.Web.UI.Page
    {
        string conStr = "server=localhost;user id=root;password=;database=new_property;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUser();
            }
        }
      private void LoadUser()
        {
            using (MySqlConnection con = new MySqlConnection(conStr))
            {
                string query = "SELECT u.userID, u.username, r.rolname, u.Status " +
                               "FROM users u JOIN role r ON u.role_id = r.role_id";
                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView2.DataSource = dt;
                GridView2.DataBind();
                GridView2.DataKeyNames = new string[] { "userID" }; 
                GridView2.DataBind();
            }
        }

        protected void GridView2_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView2.EditIndex = e.NewEditIndex;
            LoadUser();

            // Pre-select dropdown value in edit mode
            DropDownList ddl = (DropDownList)GridView2.Rows[e.NewEditIndex].FindControl("ddlEditStatus");
            string status = ((DataTable)GridView2.DataSource)?.Rows[e.NewEditIndex]["Status"].ToString();
            if (ddl != null && status != null)
            {
                ddl.SelectedValue = status;
            }
        }
      
        protected void GridView2_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView2.EditIndex = -1;
            LoadUser();
        }

        protected void GridView2_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int userID = Convert.ToInt32(GridView2.DataKeys[e.RowIndex].Value);

            TextBox txtUsername = (TextBox)GridView2.Rows[e.RowIndex].FindControl("txtUsername");
            //DropDownList ddlRole = (DropDownList)GridView2.Rows[e.RowIndex].FindControl("ddlRole");

            string newUsername = txtUsername.Text.Trim();
            //int newRoleID = Convert.ToInt32(ddlRole.SelectedValue);

            using (MySqlConnection con = new MySqlConnection(conStr))
            {
                string query = "UPDATE users SET username=@username  WHERE userID=@userID";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@username", newUsername);
                //cmd.Parameters.AddWithValue("@role_id", newRoleID);
                cmd.Parameters.AddWithValue("@userID", userID);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            GridView2.EditIndex = -1;
            LoadUser();
        }

        protected void GridView2_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ToggleStatus")
            {
                string[] args = e.CommandArgument.ToString().Split('|');
                int userID = Convert.ToInt32(args[0]);
                string currentStatus = args[1];

                // Toggle 1 ↔ 0
                string newStatus = currentStatus == "1" ? "0" : "1";

                using (MySqlConnection con = new MySqlConnection(conStr))
                {
                    string query = "UPDATE users SET Status = @Status WHERE userID = @UserID";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadUser(); // Refresh Grid
            }
        }

    }
}   
