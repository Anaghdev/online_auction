<%@ Page Title="Admin - Manage Inventory" Language="C#" MasterPageFile="~/HomeMasterPage.master" AutoEventWireup="true" CodeFile="AdminSelling.aspx.cs" Inherits="AdminSelling" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<style>
    .badge-active { background: #10b981; color:#fff; padding:3px 12px; border-radius:20px; font-size:0.78rem; font-weight:700; }
    .badge-ended  { background: #ef4444; color:#fff; padding:3px 12px; border-radius:20px; font-size:0.78rem; font-weight:700; }
    .no-bid-row td { background: rgba(251,191,36,0.08) !important; border-left: 3px solid #f59e0b !important; }
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container animate-fade" style="margin-top:40px;">
        <h2 class="text-center text-danger" style="margin-bottom:24px; font-weight:bold;">Manage Inventory</h2>

        <%-- Search Filter --%>
        <div class="well" style="padding:16px !important; margin-bottom:20px;">
            <div class="row">
                <div class="col-sm-5">
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search by item name or seller..."></asp:TextBox>
                </div>
                <div class="col-sm-3">
                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control">
                        <asp:ListItem Value="All">All Categories</asp:ListItem>
                        <asp:ListItem Value="Watches">Watches</asp:ListItem>
                        <asp:ListItem Value="Cars">Cars</asp:ListItem>
                        <asp:ListItem Value="Tech">Tech</asp:ListItem>
                        <asp:ListItem Value="Collectibles">Collectibles</asp:ListItem>
                        <asp:ListItem Value="Antique">Antique</asp:ListItem>
                        <asp:ListItem Value="Other">Other</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-sm-2">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary btn-block" OnClick="btnSearch_Click" />
                </div>
                <div class="col-sm-2">
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-default btn-block" OnClick="btnClear_Click" />
                </div>
            </div>
        </div>

        <%-- Grid --%>
        <div class="table-responsive well" style="background:transparent; padding:0 !important;">
            <asp:GridView ID="gvSelling" runat="server" CssClass="table table-bordered table-striped table-hover"
                AutoGenerateColumns="False" EmptyDataText="No products found."
                OnRowCommand="gvSelling_RowCommand" OnRowDataBound="gvSelling_RowDataBound"
                DataKeyNames="ProductId">
                <Columns>
                    <asp:BoundField DataField="ProductId" HeaderText="#" />
                    <asp:BoundField DataField="Itemname" HeaderText="Item Name" />
                    <asp:BoundField DataField="Itemmanufacturer" HeaderText="Description" />
                    <asp:BoundField DataField="SellerUsername" HeaderText="Seller" />
                    <asp:BoundField DataField="Itemprice" HeaderText="Current Price" DataFormatString="${0:N2}" />
                    <asp:BoundField DataField="BidCount" HeaderText="Total Bids" />
                    <asp:BoundField DataField="Itemdate" HeaderText="End Date" />
                    <asp:BoundField DataField="Itemcategory" HeaderText="Category" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:Literal ID="litStatus" runat="server"></asp:Literal>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteProduct"
                                CommandArgument='<%# Eval("ProductId") %>'
                                CssClass="btn btn-xs btn-danger"
                                OnClientClick="return confirm('Delete this product and ALL its bids? This cannot be undone.');">
                                🗑️ Delete
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
        <asp:Label ID="lblMessage" runat="server" Visible="false" style="display:block; margin-top:10px;"></asp:Label>
    </div>
</asp:Content>
