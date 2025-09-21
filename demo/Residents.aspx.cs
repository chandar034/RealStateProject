using MySql.Data.MySqlClient;
using System;
using System.Web.UI;
using System.Xml.Linq;

namespace demo
{
    public partial class Residents : System.Web.UI.Page
    {
        string conStr = "server=127.0.0.1;user id=root;password=;database=new_property;";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void savebtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtname.Text) ||
                string.IsNullOrWhiteSpace(txtnic.Text) ||
                string.IsNullOrWhiteSpace(txtnumber.Text) ||
                string.IsNullOrWhiteSpace(txtemail.Text) ||
                string.IsNullOrWhiteSpace(payment.Text) ||
                string.IsNullOrWhiteSpace(txtadress.Text) ||
                string.IsNullOrWhiteSpace(txtMoveIn.Text) ||
                string.IsNullOrWhiteSpace(ddlStatus.Text))
            {
                Response.Write("<script>alert('Please fill all required fields.');</script>");
                return;
            }
            using (MySqlConnection conn = new MySqlConnection(conStr))
            {
                conn.Open();
                string ResidentName = txtname.Text.Trim();
                string nic = txtnic.Text.Trim();
                string phone = txtnumber.Text.Trim();
                string email = txtemail.Text.Trim();
                string rent_amount = payment.Text.Trim();
                string address = txtadress.Text.Trim();
                string moveInDate = txtMoveIn.Text.Trim();
                string status = ddlStatus.SelectedValue;

                string checkQuery = "SELECT COUNT(*) FROM residents WHERE CNIC = @CNIC";
                MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@CNIC", nic);
                int userExists = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (userExists > 0)
                {
                    Response.Write("<script>alert('resident already exists!');</script>");
                    return;
                }

               
                string query = @"INSERT INTO residents  
                                (FullName, CNIC, PhoneNumber, Email, rent_amount, Address, MoveInDate, Status)  
                                VALUES (@FullName, @CNIC, @Phone, @Email, @rent_amount, @Address, @MoveInDate, @Status)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FullName", ResidentName);
                    cmd.Parameters.AddWithValue("@CNIC", nic);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@rent_amount", Convert.ToDecimal(rent_amount));
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@MoveInDate", moveInDate);
                    cmd.Parameters.AddWithValue("@Status", status);

                    cmd.ExecuteNonQuery();
                }


                Response.Redirect("Residenters.aspx");
            }
        }

    }
    }
