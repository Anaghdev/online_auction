using System;
using System.Web.UI;
using System.Data;
using Oracle.DataAccess.Client;
using System.Configuration;

public partial class MySellingPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
            Response.Redirect("LoginPage.aspx");

        if (!IsPostBack)
            LoadMyItems();
    }

    private void LoadMyItems()
    {
        string connString = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;
        using (OracleConnection conn = new OracleConnection(connString))
        {
            try
            {
                string query = "SELECT ProductId, ProductName, Description, Category, TimeRemaining, CurrentBid FROM Products WHERE SellerId = :SellerId ORDER BY ProductId DESC";
                OracleDataAdapter da = new OracleDataAdapter(query, conn);
                da.SelectCommand.Parameters.Add(":SellerId", OracleDbType.Int32).Value = Convert.ToInt32(Session["UserId"]);
                
                DataTable dt = new DataTable();
                da.Fill(dt);
                
                gvMyItems.DataSource = dt;
                gvMyItems.DataBind();
            }
            catch (Exception ex)
            {
                lblError.Text = "Error loading items: " + ex.Message;
                lblError.Visible = true;
            }
        }
    }
}
