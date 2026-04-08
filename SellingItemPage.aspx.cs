using System;
using System.Web.UI;
using Oracle.DataAccess.Client;
using System.Configuration;

public partial class SellingItemPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
        {
            Response.Redirect("LoginPage.aspx");
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Page.IsValid)
        {
            string connString = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;
            using (OracleConnection conn = new OracleConnection(connString))
            {
                try
                {
                    string query = "INSERT INTO Products (ProductName, Description, CurrentBid, TimeRemaining, Category, SellerId) VALUES (:pName, :pDesc, :pPrice, :pTime, :pCat, :pSellerId)";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.BindByName = true;
                    cmd.Parameters.Add(":pName", OracleDbType.Varchar2).Value = txtName.Text.Trim();
                    cmd.Parameters.Add(":pDesc", OracleDbType.Varchar2).Value = txtDescription.Text.Trim();
                    cmd.Parameters.Add(":pPrice", OracleDbType.Decimal).Value = Convert.ToDecimal(txtPrice.Text.Trim());
                    cmd.Parameters.Add(":pTime", OracleDbType.Varchar2).Value = txtDate.Text.Trim();
                    cmd.Parameters.Add(":pCat", OracleDbType.Varchar2).Value = ddlCategory.SelectedValue;
                    cmd.Parameters.Add(":pSellerId", OracleDbType.Int32).Value = Convert.ToInt32(Session["UserId"]);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    lblMessage.Text = "Item successfully listed for auction!";
                    lblMessage.CssClass = "alert alert-success";
                    lblMessage.Visible = true;
                    
                    txtName.Text = ""; txtDescription.Text = ""; txtPrice.Text = ""; txtDate.Text = "";
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error: " + ex.Message;
                    lblMessage.CssClass = "alert alert-danger";
                    lblMessage.Visible = true;
                }
            }
        }
    }
}
