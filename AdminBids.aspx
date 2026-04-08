<%@ Page Title="Admin - Manage Bids" Language="C#" MasterPageFile="~/HomeMasterPage.master" AutoEventWireup="true" CodeFile="AdminBids.aspx.cs" Inherits="AdminBids" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<style>
    .stat-card { background: rgba(37,99,235,0.15); border: 1px solid rgba(37,99,235,0.3); border-radius: 14px; padding: 18px 22px; text-align:center; }
    .stat-card .stat-num { font-size: 2rem; font-weight: 800; color: #38bdf8; }
    .stat-card .stat-lbl { font-size: 0.8rem; color: #94a3b8; text-transform: uppercase; letter-spacing: 1px; }
    .winning-row td { background: rgba(16,185,129,0.12) !important; border-left: 3px solid #10b981 !important; }
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container animate-fade" style="margin-top:40px;">
        <h2 class="text-center text-danger" style="margin-bottom:24px; font-weight:bold;">Manage Bids</h2>

        <%-- Summary Stats --%>
        <div class="row" style="margin-bottom:28px;">
            <div class="col-sm-4"><div class="stat-card"><div class="stat-num"><asp:Label ID="lblTotalBids" runat="server">0</asp:Label></div><div class="stat-lbl">📊 Total Bids</div></div></div>
            <div class="col-sm-4"><div class="stat-card"><div class="stat-num">$<asp:Label ID="lblHighestBid" runat="server">0</asp:Label></div><div class="stat-lbl">💰 Highest Bid</div></div></div>
            <div class="col-sm-4"><div class="stat-card"><div class="stat-num"><asp:Label ID="lblTopBidder" runat="server">-</asp:Label></div><div class="stat-lbl">👤 Most Active Bidder</div></div></div>
        </div>

        <%-- Search Filter --%>
        <div class="well" style="padding:16px !important; margin-bottom:20px;">
            <div class="row">
                <div class="col-sm-8">
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search by username or item name..."></asp:TextBox>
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
            <asp:GridView ID="gvBids" runat="server" CssClass="table table-bordered table-striped table-hover"
                AutoGenerateColumns="False" EmptyDataText="No bids found."
                OnRowCommand="gvBids_RowCommand" OnRowDataBound="gvBids_RowDataBound"
                DataKeyNames="BidId">
                <Columns>
                    <asp:BoundField DataField="BidId" HeaderText="#" />
                    <asp:BoundField DataField="ItemID" HeaderText="Item ID" />
                    <asp:BoundField DataField="Itemname" HeaderText="Item Name" />
                    <asp:BoundField DataField="Itemcategory" HeaderText="Category" />
                    <asp:BoundField DataField="Itemprice" HeaderText="Current Price" DataFormatString="${0:N2}" />
                    <asp:BoundField DataField="Username" HeaderText="Bidder" />
                    <asp:BoundField DataField="BiddingPrice" HeaderText="Bid Amount" DataFormatString="${0:N2}" />
                    <asp:BoundField DataField="BidDate" HeaderText="Bid Date" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
                    <asp:TemplateField HeaderText="Action">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteBid"
                                CommandArgument='<%# Eval("BidId") %>'
                                CssClass="btn btn-xs btn-danger"
                                OnClientClick="return confirm('Delete this bid? The product price will revert to the next highest bid.');">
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
