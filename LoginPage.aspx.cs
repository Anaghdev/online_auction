using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Oracle.DataAccess.Client;
using System.Configuration;

public partial class LoginPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["reg"] == "success" && !IsPostBack)
        {
            lblMessage.Text = "Registration Successful! Please login.";
            lblMessage.CssClass = "alert alert-success";
            lblMessage.Visible = true;
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            string connString = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;
            
            using (OracleConnection conn = new OracleConnection(connString))
            {
                try
                {
                    string query = "SELECT UserId, Username, FullName FROM Users WHERE Username = :Username AND Password = :Password";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add(":Username", OracleDbType.Varchar2).Value = username;
                    cmd.Parameters.Add(":Password", OracleDbType.Varchar2).Value = password;
                    
                    conn.Open();
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Session["UserId"] = reader["UserId"].ToString();
                            Session["Username"] = reader["Username"].ToString();
                            Session["FullName"] = reader["FullName"].ToString();
                            Response.Redirect("HomePage.aspx");
                        }
                        else
                        {
                            lblMessage.Text = "Invalid Username or Password";
                            lblMessage.CssClass = "alert alert-danger";
                            lblMessage.Visible = true;
                        }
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
