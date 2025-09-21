using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace demo
{
    public partial class ownerList : System.Web.UI.Page
    {
        string conStr = "server=localhost;user id=root;password=;database=new_property;";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                loadowner();
            }
        }
        private void loadowner()
        {
            using (MySqlConnection con = new MySqlConnection(conStr))
            {
                string query = "SELECT id, ownername,  Padress from properties";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataAdapter sda = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                GridView3.DataSource = dt;
                GridView3.DataBind();


            }

        }
        protected void GridView3_RowEditing(Object sender, GridViewEditEventArgs e)
        {
            GridView3.EditIndex = e.NewEditIndex;
            loadowner();

        }
        protected void RowCancelingEdit()
        {
            GridView3.EditIndex = -1;
            loadowner();
        }
        protected void GridViewRowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(GridView3.DataKeys[e.RowIndex].Value);
            string ownername = ((TextBox)GridView3.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
            string Padress = ((TextBox)GridView3.Rows[e.RowIndex].Cells[2].Controls[1]).Text;   

        }
    }
   
}