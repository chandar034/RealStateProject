using MySql.Data.MySqlClient;
using System;
using System.IO;
using System.Web.UI;
using System.Xml.Linq;



namespace demo
{
    public partial class AddProperty : Page
    {
        string mysqlcon = "server=127.0.0.1; user=root; database=new_Property; password=";

        protected void Page_Load(object sender, EventArgs e)
        {
                   

                    
                }


        protected void btnSave_Click(object sender, EventArgs e)
        {
        }




        protected void save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Pname.Text) ||
                string.IsNullOrWhiteSpace(ownername.Text) ||
                string.IsNullOrWhiteSpace(rtn.Text) ||
                string.IsNullOrWhiteSpace(ddlPropertyType.Text) ||
                string.IsNullOrWhiteSpace(Padress.Text) ||
                string.IsNullOrWhiteSpace(txtDescription.Text) ||
                string.IsNullOrWhiteSpace(Pstatus.Text))

            {
                Response.Write("<script>alert('Please fill all required fields before saving.');</script>");
                return;
            }




            using (MySqlConnection conn = new MySqlConnection(mysqlcon))
            {
                conn.Open();

                string propertyName = Pname.Text.Trim();
                string name = ownername.Text.Trim();
                string rent = rtn.Text.Trim();
                string propertyType = ddlPropertyType.SelectedValue;
                string PropertyAdress = Padress.Text.Trim();
                string desc = txtDescription.Text.Trim();
                string status = Pstatus.SelectedValue;
                string imagePath = "";

                string folderPath = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                if (fileUploadImage.HasFile)
                {
                    string filename = DateTime.Now.ToString("yyyyMMddHHmmssfff") +
                                      Path.GetExtension(fileUploadImage.FileName);
                    string fullPath = Path.Combine(folderPath, filename);
                    fileUploadImage.SaveAs(fullPath);
                    imagePath = "Uploads/" + filename;
                }


                string query = @"INSERT INTO properties 
                                (Pname, ownername, rent, propertyType, Padress, description, Pstatus, imagePath) 
                                VALUES (@Pname, @name, @rent, @type, @Padress, @desc, @Pstatus, @img)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Pname", propertyName);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@rent", rent);
                cmd.Parameters.AddWithValue("@type", propertyType);
                cmd.Parameters.AddWithValue("@Padress", PropertyAdress);
                cmd.Parameters.AddWithValue("@desc", desc);
                cmd.Parameters.AddWithValue("@Pstatus", status);
                cmd.Parameters.AddWithValue("@img", imagePath);

                cmd.ExecuteNonQuery();
                conn.Close();
            }

            Response.Redirect("properties.aspx");
        }
    }
    }


