using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
namespace demo
{
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
            Response.Cache.SetNoStore();

            // Session check
            if (Session["username"] == null)
            {
                Response.Redirect("home.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            //if (Request.UrlReferrer == null || !Request.UrlReferrer.ToString().Contains("index.aspx"))
            //{
            //    Response.Redirect("home.aspx", true);
            //    return;
            //}

        

            if (!IsPostBack)
            {
                LoadProperties();
                getonwer();
                getrenter();
                getTotalRent();
            }

        }
    private void LoadProperties()
        {
            string mysqlcon = "server= 127.0.0.1; user=root;;database=new_property;password=";
            using (MySqlConnection conn = new MySqlConnection(mysqlcon))
            {
                conn.Open();
                string query = "select count(*) from properties";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                int total = Convert.ToInt32(cmd.ExecuteScalar());
                lblTotalProperties.Text = total.ToString();
            }
        }
        private void getonwer()
        {
            string mysqlcon = "server = 127.0.0.1; user = root; password=; database = new_property";
            using (MySqlConnection conn = new MySqlConnection(mysqlcon))
            {
                conn.Open();
                string query = "select count(DISTINCT  ownername) from properties";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                int total = Convert.ToInt32(cmd.ExecuteScalar());
                lblTotalOwners.Text = total.ToString();


            }
        }
        private void getrenter()
        {

            string mysqlcon = "server = 127.0.0.1; user = root; password=; database = new_property";
            using (MySqlConnection conn = new MySqlConnection(mysqlcon))
            {
                conn.Open();
                string query = "select count(*) from residents";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                int total = Convert.ToInt32(cmd.ExecuteScalar());
                lblTotalRenter.Text = total.ToString();
            }
        }
        private void getTotalRent()
        {
            string mysqlcon = "server=127.0.0.1;user=root;password=;database=new_property";
            using (MySqlConnection conn = new MySqlConnection(mysqlcon))
            {
                conn.Open();
                string query = "SELECT IFNULL(SUM(rent_amount), 0) FROM residents"; 
                MySqlCommand cmd = new MySqlCommand(query, conn);

                decimal total = Convert.ToDecimal(cmd.ExecuteScalar());
               payment.Text = total.ToString("N0");
            }
        }

    }
}
