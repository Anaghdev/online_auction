using System;
using System.Web.UI;
using System.Data;
using Oracle.DataAccess.Client;
using System.Configuration;

public partial class AdminUsers : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Username"] == null || Session["Username"].ToString() != "admin")
            Response.Redirect("LoginPage.aspx");

        if (!IsPostBack)
            LoadUsers();
    }

    private void LoadUsers()
    {
        string connString = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;
        using (OracleConnection conn = new OracleConnection(connString))
        {
            try
            {
                string query = "SELECT UserId AS \"#\", Username, FullName AS Firstname, 'Doe' AS Lastname, Email, '-' AS Gender, '-' AS Address, '-' AS Mobile FROM Users ORDER BY UserId";
                OracleDataAdapter da = new OracleDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvUsers.DataSource = dt;
                gvUsers.DataBind();
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
                lblError.Visible = true;
            }
        }
    }
}
