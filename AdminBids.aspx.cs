using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Oracle.DataAccess.Client;
using System.Configuration;

public partial class AdminBids : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Username"] == null || Session["Username"].ToString() != "admin")
            Response.Redirect("LoginPage.aspx");

        if (!IsPostBack)
        {
            LoadBids("");
            LoadStats();
        }
    }

    private void LoadStats()
    {
        string connString = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;
        using (OracleConnection conn = new OracleConnection(connString))
        {
            try
            {
                conn.Open();
                // Total bids
                OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM Bids", conn);
                lblTotalBids.Text = cmd.ExecuteScalar().ToString();

                // Highest bid
                cmd.CommandText = "SELECT NVL(MAX(BidAmount), 0) FROM Bids";
                lblHighestBid.Text = Convert.ToDecimal(cmd.ExecuteScalar()).ToString("N2");

                // Most active bidder
                cmd.CommandText = @"SELECT u.Username FROM Users u 
                                    JOIN (SELECT UserId, COUNT(*) AS cnt FROM Bids GROUP BY UserId ORDER BY cnt DESC) top ON u.UserId = top.UserId
                                    WHERE ROWNUM = 1";
                object result = cmd.ExecuteScalar();
                lblTopBidder.Text = (result != null && result != DBNull.Value) ? result.ToString() : "-";
            }
            catch { }
        }
    }

    private void LoadBids(string search)
    {
        string connString = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;
        using (OracleConnection conn = new OracleConnection(connString))
        {
            try
            {
                string query = @"SELECT b.BidId, p.ProductId AS ItemID, p.ProductName AS Itemname, p.Description AS Itemmanufacturer, 
                                        p.CurrentBid AS Itemprice, p.Category AS Itemcategory, u.UserId, u.Username, b.BidAmount AS BiddingPrice,
                                        b.BidDate
                                 FROM Bids b 
                                 JOIN Products p ON b.ProductId = p.ProductId 
                                 JOIN Users u ON b.UserId = u.UserId";

                if (!string.IsNullOrEmpty(search))
                    query += " WHERE LOWER(u.Username) LIKE :s OR LOWER(p.ProductName) LIKE :s";

                query += " ORDER BY b.BidId DESC";

                OracleCommand cmd = new OracleCommand(query, conn);
                cmd.BindByName = true;
                if (!string.IsNullOrEmpty(search))
                    cmd.Parameters.Add(":s", OracleDbType.Varchar2).Value = "%" + search.ToLower() + "%";

                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvBids.DataSource = dt;
                gvBids.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
            }
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        LoadBids(txtSearch.Text.Trim());
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtSearch.Text = "";
        LoadBids("");
    }

    protected void gvBids_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteBid")
        {
            int bidId = Convert.ToInt32(e.CommandArgument);
            string connString = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;
            using (OracleConnection conn = new OracleConnection(connString))
            {
                try
                {
                    conn.Open();
                    // Get ProductId and BidAmount before deleting
                    OracleCommand cmdGet = new OracleCommand("SELECT ProductId, BidAmount FROM Bids WHERE BidId = :id", conn);
                    cmdGet.Parameters.Add(":id", OracleDbType.Int32).Value = bidId;
                    OracleDataReader reader = cmdGet.ExecuteReader();
                    if (!reader.Read()) return;
                    int productId = Convert.ToInt32(reader["ProductId"]);
                    reader.Close();

                    // Delete the bid
                    OracleCommand cmdDel = new OracleCommand("DELETE FROM Bids WHERE BidId = :id", conn);
                    cmdDel.Parameters.Add(":id", OracleDbType.Int32).Value = bidId;
                    cmdDel.ExecuteNonQuery();

                    // Restore product price to next highest bid
                    OracleCommand cmdMax = new OracleCommand("SELECT NVL(MAX(BidAmount), 0) FROM Bids WHERE ProductId = :pid", conn);
                    cmdMax.Parameters.Add(":pid", OracleDbType.Int32).Value = productId;
                    decimal newBid = Convert.ToDecimal(cmdMax.ExecuteScalar());

                    OracleCommand cmdUpd = new OracleCommand("UPDATE Products SET CurrentBid = :b WHERE ProductId = :pid", conn);
                    cmdUpd.BindByName = true;
                    cmdUpd.Parameters.Add(":b", OracleDbType.Decimal).Value = newBid;
                    cmdUpd.Parameters.Add(":pid", OracleDbType.Int32).Value = productId;
                    cmdUpd.ExecuteNonQuery();

                    lblMessage.Text = "✅ Bid deleted. Product price restored to $" + newBid.ToString("N2");
                    lblMessage.CssClass = "alert alert-success";
                    lblMessage.Visible = true;

                    LoadBids(txtSearch.Text.Trim());
                    LoadStats();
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

    protected void gvBids_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView row = (DataRowView)e.Row.DataItem;
            decimal bidAmount = Convert.ToDecimal(row["BiddingPrice"]);
            decimal currentPrice = Convert.ToDecimal(row["Itemprice"]);

            // Highlight if this bid matches the current product price (winning bid)
            if (bidAmount == currentPrice)
                e.Row.CssClass += " winning-row";
        }
    }
}
