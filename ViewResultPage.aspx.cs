using System;
using System.Web.UI;
using System.Data;
using Oracle.DataAccess.Client;
using System.Configuration;

public partial class ViewResultPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            LoadResults();
    }

    private void LoadResults()
    {
        string connString = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;
        using (OracleConnection conn = new OracleConnection(connString))
        {
            try
            {
                string query = @"
                    SELECT p.ProductId, p.ProductName, p.Category, p.TimeRemaining,
                           u.FullName AS SoldBy,
                           p.CurrentBid,
                           p.CurrentBid AS StartPrice,
                           (SELECT COUNT(*) FROM Bids b WHERE b.ProductId = p.ProductId) AS BidCount,
                           (SELECT u2.Username FROM Bids b2 
                            JOIN Users u2 ON b2.UserId = u2.UserId 
                            WHERE b2.ProductId = p.ProductId 
                            AND b2.BidAmount = (SELECT MAX(BidAmount) FROM Bids WHERE ProductId = p.ProductId)
                            AND ROWNUM = 1) AS HighestBidder
                    FROM Products p
                    JOIN Users u ON p.SellerId = u.UserId
                    ORDER BY p.ProductId DESC";

                OracleDataAdapter da = new OracleDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Add a computed column for login state
                dt.Columns.Add("IsLoggedIn", typeof(bool));
                foreach (DataRow row in dt.Rows)
                    row["IsLoggedIn"] = (Session["UserId"] != null);

                // Fix null HighestBidder
                foreach (DataRow row in dt.Rows)
                    if (row["HighestBidder"] == DBNull.Value)
                        row["HighestBidder"] = "No bids yet";

                rptResults.DataSource = dt;
                rptResults.DataBind();
            }
            catch (Exception ex)
            {
                lblError.Text = "Failed to load results: " + ex.Message;
                lblError.Visible = true;
            }
        }
    }

    protected string GetCategoryIcon(string category)
    {
        switch (category?.ToLower())
        {
            case "watches":     return "⌚";
            case "cars":        return "🚗";
            case "tech":        return "💻";
            case "collectibles":return "🏺";
            case "antique":     return "🏛️";
            default:            return "📦";
        }
    }

    protected string GetStatusBadge(string timeRemaining)
    {
        if (string.IsNullOrEmpty(timeRemaining) || timeRemaining == "-")
            return "<span class='badge-ended'>Ended</span>";
        return "<span class='badge-active'>● Active</span>";
    }

    protected string GetBidButton(string productId, bool isLoggedIn)
    {
        if (isLoggedIn && Session["Username"]?.ToString() != "admin")
            return string.Format("<a href='BiddingPage.aspx?id={0}' class='btn btn-warning btn-sm' style='border-radius:10px; font-weight:700;'>💰 Bid Now</a>", productId);
        if (!isLoggedIn)
            return "<a href='LoginPage.aspx' class='btn btn-default btn-sm' style='border-radius:10px;'>🔐 Login to Bid</a>";
        return "";
    }
}
