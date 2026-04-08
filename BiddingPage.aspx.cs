using System;
using System.Web.UI;
using Oracle.DataAccess.Client;
using System.Configuration;

public partial class BiddingPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserId"] == null)
            Response.Redirect("LoginPage.aspx");

        if (!IsPostBack)
        {
            if (Session["Username"] != null && Session["Username"].ToString() == "admin")
            {
                lblMessage.Text = "SECURITY OVERSIGHT: Administrators cannot participate in bidding on the platform.";
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
                btnBidNow.Enabled = false;
                txtBidAmount.Enabled = false;
            }

            if (Request.QueryString["id"] != null)
                LoadProductDetails(Request.QueryString["id"]);
            else
                Response.Redirect("ProductsPage.aspx");
        }
    }

    private void LoadProductDetails(string productId)
    {
        string connString = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;
        using (OracleConnection conn = new OracleConnection(connString))
        {
            try
            {
                string query = "SELECT ProductName, Description, CurrentBid, Category FROM Products WHERE ProductId = :Id";
                OracleCommand cmd = new OracleCommand(query, conn);
                cmd.Parameters.Add(":Id", OracleDbType.Int32).Value = Convert.ToInt32(productId);
                
                conn.Open();
                using (OracleDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblProductName.Text = reader["ProductName"].ToString();
                        lblManufacturer.Text = reader["Description"].ToString();
                        lblPrice.Text = reader["CurrentBid"].ToString();
                        lblCategory.Text = reader["Category"].ToString();
                        
                        // Store current bid in viewstate to validate against
                        ViewState["CurrentBid"] = Convert.ToDecimal(reader["CurrentBid"]);
                    }
                    else
                    {
                        Response.Redirect("ProductsPage.aspx");
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading product: " + ex.Message;
                lblMessage.Visible = true;
                lblMessage.CssClass = "alert alert-danger";
            }
        }
    }

    protected void btnBidNow_Click(object sender, EventArgs e)
    {
        if (Page.IsValid && Request.QueryString["id"] != null)
        {
            decimal newBid = Convert.ToDecimal(txtBidAmount.Text.Trim());
            decimal currentBid = Convert.ToDecimal(ViewState["CurrentBid"]);
            
            if (newBid <= currentBid)
            {
                lblMessage.Text = "Your bid must be higher than the current price!";
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
                return;
            }

            string productId = Request.QueryString["id"];
            string userId = Session["UserId"].ToString();
            string connString = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;
            
            using (OracleConnection conn = new OracleConnection(connString))
            {
                try
                {
                    conn.Open();
                    string updateProduct = "UPDATE Products SET CurrentBid = :NewBid WHERE ProductId = :ProductId";
                    OracleCommand cmdUpdate = new OracleCommand(updateProduct, conn);
                    cmdUpdate.Parameters.Add(":NewBid", OracleDbType.Decimal).Value = newBid;
                    cmdUpdate.Parameters.Add(":ProductId", OracleDbType.Int32).Value = Convert.ToInt32(productId);
                    cmdUpdate.ExecuteNonQuery();

                    string insertBid = "INSERT INTO Bids (ProductId, UserId, BidAmount) VALUES (:ProductId, :UserId, :NewBid)";
                    OracleCommand cmdInsert = new OracleCommand(insertBid, conn);
                    cmdInsert.Parameters.Add(":ProductId", OracleDbType.Int32).Value = Convert.ToInt32(productId);
                    cmdInsert.Parameters.Add(":UserId", OracleDbType.Int32).Value = Convert.ToInt32(userId);
                    cmdInsert.Parameters.Add(":NewBid", OracleDbType.Decimal).Value = newBid;
                    cmdInsert.ExecuteNonQuery();
                    
                    lblMessage.Text = "Bid placed successfully!";
                    lblMessage.CssClass = "alert alert-success";
                    lblMessage.Visible = true;
                    
                    // Reload the price
                    LoadProductDetails(productId);
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error placing bid: " + ex.Message;
                    lblMessage.CssClass = "alert alert-danger";
                    lblMessage.Visible = true;
                }
            }
        }
    }
}
