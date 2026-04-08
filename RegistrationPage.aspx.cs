using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Oracle.DataAccess.Client;
using System.Configuration;

public partial class RegistrationPage : System.Web.UI.Page
{
    protected void btnRegister_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            string connString = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;
            
            using (OracleConnection conn = new OracleConnection(connString))
            {
                try
                {
                    string query = "INSERT INTO Users (FullName, Username, Password, Email) VALUES (:FullName, :Username, :Password, :Email)";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    
                    cmd.Parameters.Add(":FullName", OracleDbType.Varchar2).Value = txtName.Text.Trim();
                    cmd.Parameters.Add(":Username", OracleDbType.Varchar2).Value = txtUsername.Text.Trim();
                    cmd.Parameters.Add(":Password", OracleDbType.Varchar2).Value = txtPassword.Text.Trim();
                    cmd.Parameters.Add(":Email", OracleDbType.Varchar2).Value = txtEmail.Text.Trim();
                    
                    conn.Open();
                    int result = cmd.ExecuteNonQuery();
                    
                    if (result > 0)
                    {
                        Response.Redirect("LoginPage.aspx?reg=success");
                    }
                }
                catch (OracleException ex)
                {
                    lblMessage.Text = "Database Error: " + ex.Message;
                    lblMessage.Visible = true;
                    lblMessage.CssClass = "alert alert-danger";
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "An error occurred: " + ex.Message;
                    lblMessage.Visible = true;
                    lblMessage.CssClass = "alert alert-danger";
                }
            }
        }
    }
}
