using Google.Protobuf.WellKnownTypes;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Data.SqlTypes;
using System.Web.UI.WebControls;

namespace demo
{
    public partial class properties : System.Web.UI.Page
    {
        string conStr = "server=localhost;user id=root;password=;database=new_property;";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["username"] == null)
            {
                Response.Redirect("index.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            if (!IsPostBack)
            {
                LoadProperties();
            }
        }

        private void LoadProperties()
        {
           
            using (MySqlConnection con = new MySqlConnection(conStr))
            {
                string query = "SELECT id, Pname, ownername,  Pstatus from properties";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }

        }
        protected void GridView1_RowEditing(Object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            LoadProperties();

        }
        protected void GridView1_RowCancelingEdit(Object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;

            LoadProperties();
        }
        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);
            string Pname = ((TextBox)GridView1.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
            string ownername = ((TextBox)GridView1.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
            string Pstatus = ((TextBox)GridView1.Rows[e.RowIndex].Cells[3].Controls[0]).Text;

            using (MySqlConnection con = new MySqlConnection(conStr))
            {
                con.Open();
                string query = "UPDATE properties SET Pname=@Pname, ownername=@ownername, Pstatus=@Pstatus WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Pname", Pname);
                cmd.Parameters.AddWithValue("@ownername", ownername);
                cmd.Parameters.AddWithValue("@Pstatus", Pstatus);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            GridView1.EditIndex = -1;
            LoadProperties();
        }

    }

}
