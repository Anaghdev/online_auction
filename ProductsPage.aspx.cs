using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Oracle.DataAccess.Client;
using System.Configuration;

public partial class ProductsPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadProducts();
        }
    }

    protected void txtSearch_TextChanged(object sender, EventArgs e)
    {
        LoadProducts();
    }

    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadProducts();
    }

    private void LoadProducts()
    {
        string searchTerm = txtSearch.Text.Trim();
        string category = ddlCategory.SelectedValue;

        string connString = ConfigurationManager.ConnectionStrings["OracleDBConnection"].ConnectionString;
        
        using (OracleConnection conn = new OracleConnection(connString))
        {
            try
            {
                string query = "SELECT ProductId, ProductName, Description, CurrentBid, TimeRemaining, Category FROM Products WHERE 1=1";
                if (!string.IsNullOrEmpty(searchTerm)) 
                    query += " AND LOWER(ProductName) LIKE :SearchTerm";
                if (category != "All")
                    query += " AND Category = :Category";

                OracleCommand cmd = new OracleCommand(query, conn);
                cmd.BindByName = true;
                if (!string.IsNullOrEmpty(searchTerm))
                    cmd.Parameters.Add(":SearchTerm", OracleDbType.Varchar2).Value = "%" + searchTerm.ToLower() + "%";
                if (category != "All")
                    cmd.Parameters.Add(":Category", OracleDbType.Varchar2).Value = category;

                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                
                conn.Open();
                da.Fill(dt);
                
                if (dt.Rows.Count > 0)
                {
                    rptProducts.DataSource = dt;
                    rptProducts.DataBind();
                }
                else
                {
                    ShowDummyData(searchTerm, category);
                }
            }
            catch (OracleException)
            {
                ShowDummyData(searchTerm, category);
            }
        }
    }

    private void ShowDummyData(string search, string cat)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("ProductId");
        dt.Columns.Add("ProductName");
        dt.Columns.Add("Description");
        dt.Columns.Add("CurrentBid");
        dt.Columns.Add("TimeRemaining");
        dt.Columns.Add("Category");

        var rows = new List<string[]>{
            new[]{"1", "Vintage Rolex Daytona", "A classic timepiece in mint condition.", "12,500", "2h 45m", "Watches"},
            new[]{"2", "1967 Shelby GT500", "Legendary muscle car with original parts.", "85,000", "5h 12m", "Cars"},
            new[]{"3", "Bose Noise Cancelling 700", "State-of-the-art wireless headphones.", "250", "45m", "Tech"},
            new[]{"4", "Rare 1st Ed. Charizard", "PSA 10 Gem Mint holographic card.", "4,200", "1d 2h", "Collectibles"},
            new[]{"5", "MacBook Pro M3 Max", "Ultimate performance for creators.", "3,100", "8h 15m", "Tech"},
            new[]{"6", "Art Deco Gold Ring", "Authentic 1920s diamond setting.", "1,800", "3h 20m", "Collectibles"}
        };

        foreach (var row in rows)
        {
            if ((cat == "All" || row[5] == cat) && (string.IsNullOrEmpty(search) || row[1].ToLower().Contains(search.ToLower())))
            {
                dt.Rows.Add(row);
            }
        }

        rptProducts.DataSource = dt;
        rptProducts.DataBind();
    }
}
