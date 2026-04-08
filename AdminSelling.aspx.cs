using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Oracle.DataAccess.Client;
using System.Configuration;

public partial class AdminSelling : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["Username"] == null || Session["Username"].ToString() != "admin")
            Response.Redirect("LoginPage.aspx");

        if (!IsPostBack)
            LoadSelling("", "All");
    }

    private void LoadSelling(string search, string category)
    {
        string connString = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;
        using (OracleConnection conn = new OracleConnection(connString))
        {
            try
            {
                string query = @"SELECT p.ProductId, p.ProductName AS Itemname, p.Description AS Itemmanufacturer,
                                        u.Username AS SellerUsername,
                                        p.CurrentBid AS Itemprice, p.TimeRemaining AS Itemdate, p.Category AS Itemcategory,
                                        (SELECT COUNT(*) FROM Bids b WHERE b.ProductId = p.ProductId) AS BidCount
                                 FROM Products p
                                 JOIN Users u ON p.SellerId = u.UserId
                                 WHERE 1=1";

                if (!string.IsNullOrEmpty(search))
                    query += " AND (LOWER(p.ProductName) LIKE :s OR LOWER(u.Username) LIKE :s)";
                if (category != "All")
                    query += " AND p.Category = :cat";

                query += " ORDER BY p.ProductId DESC";

                OracleCommand cmd = new OracleCommand(query, conn);
                cmd.BindByName = true;
                if (!string.IsNullOrEmpty(search))
                    cmd.Parameters.Add(":s", OracleDbType.Varchar2).Value = "%" + search.ToLower() + "%";
                if (category != "All")
                    cmd.Parameters.Add(":cat", OracleDbType.Varchar2).Value = category;

                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvSelling.DataSource = dt;
                gvSelling.DataBind();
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
        LoadSelling(txtSearch.Text.Trim(), ddlCategory.SelectedValue);
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtSearch.Text = "";
        ddlCategory.SelectedIndex = 0;
        LoadSelling("", "All");
    }

    protected void gvSelling_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteProduct")
        {
            int productId = Convert.ToInt32(e.CommandArgument);
            string connString = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;
            using (OracleConnection conn = new OracleConnection(connString))
            {
                try
                {
                    conn.Open();
                    // Delete bids first
                    OracleCommand cmdBids = new OracleCommand("DELETE FROM Bids WHERE ProductId = :pid", conn);
                    cmdBids.Parameters.Add(":pid", OracleDbType.Int32).Value = productId;
                    cmdBids.ExecuteNonQuery();

                    // Delete product
                    OracleCommand cmdProd = new OracleCommand("DELETE FROM Products WHERE ProductId = :pid", conn);
                    cmdProd.Parameters.Add(":pid", OracleDbType.Int32).Value = productId;
                    cmdProd.ExecuteNonQuery();

                    lblMessage.Text = "✅ Product and all its bids have been permanently deleted.";
                    lblMessage.CssClass = "alert alert-success";
                    lblMessage.Visible = true;

                    LoadSelling(txtSearch.Text.Trim(), ddlCategory.SelectedValue);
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

    protected void gvSelling_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView row = (DataRowView)e.Row.DataItem;
            int bidCount = Convert.ToInt32(row["BidCount"]);
            string timeRemaining = row["Itemdate"].ToString();

            // Status badge
            Literal litStatus = (Literal)e.Row.FindControl("litStatus");
            if (litStatus != null)
            {
                if (string.IsNullOrEmpty(timeRemaining) || timeRemaining == "-")
                    litStatus.Text = "<span class='badge-ended'>Ended</span>";
                else
                    litStatus.Text = "<span class='badge-active'>● Active</span>";
            }

            // Amber row for no bids
            if (bidCount == 0)
                e.Row.CssClass += " no-bid-row";
        }
    }
}
