using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace demo
{
    public partial class Residenters : System.Web.UI.Page
    {
        string conStr = "server=localhost;user id=root;password=;database=new_property;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                loadResidenter();
            }
        }

        private void loadResidenter()
        {
            using (MySqlConnection con = new MySqlConnection(conStr))
            {
                con.Open();
                string query = "SELECT ResidentID, FullName, PhoneNumber, rent_amount, Address, MoveInDate, Status FROM residents";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                GridView2.DataSource = dt;
                GridView2.DataBind();
            }
        }

        protected void GridView2_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView2.EditIndex = e.NewEditIndex;
            loadResidenter();
        }

        protected void GridView2_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView2.EditIndex = -1;
            loadResidenter();
        }

        protected void GridView2_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(GridView2.DataKeys[e.RowIndex].Value);

            string fullName = ((TextBox)GridView2.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
            string phone = ((TextBox)GridView2.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
            string rent = ((TextBox)GridView2.Rows[e.RowIndex].Cells[3].Controls[0]).Text;
            string address = ((TextBox)GridView2.Rows[e.RowIndex].Cells[4].Controls[0]).Text;
            string moveIn = ((TextBox)GridView2.Rows[e.RowIndex].Cells[5].Controls[0]).Text;
            string status = ((TextBox)GridView2.Rows[e.RowIndex].Cells[6].Controls[0]).Text;

            using (MySqlConnection con = new MySqlConnection(conStr))
            {
                con.Open();
                string query = @"UPDATE residents 
                                 SET FullName=@FullName, PhoneNumber=@PhoneNumber, rent_amount=@Rent, 
                                     Address=@Address, MoveInDate=@MoveInDate, Status=@Status 
                                 WHERE ResidentID=@id";

                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@PhoneNumber", phone);
                cmd.Parameters.AddWithValue("@Rent", rent);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@MoveInDate", moveIn);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
                   
            }

            GridView2.EditIndex = -1;
            loadResidenter();
        }
    }
}
