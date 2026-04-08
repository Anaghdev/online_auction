<%@ Page Title="View Results" Language="C#" MasterPageFile="~/HomeMasterPage.master" AutoEventWireup="true" CodeFile="ViewResultPage.aspx.cs" Inherits="ViewResultPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<style>
    .result-card { background: rgba(30,41,59,0.7); border: 1px solid rgba(255,255,255,0.1); border-radius: 18px; padding: 20px 24px; margin-bottom: 22px; }
    .category-icon { font-size: 3.5rem; line-height: 1; }
    .badge-active { background: #10b981; color: #fff; padding: 4px 14px; border-radius: 20px; font-size: 0.8rem; font-weight: 700; }
    .badge-ended  { background: #ef4444; color: #fff; padding: 4px 14px; border-radius: 20px; font-size: 0.8rem; font-weight: 700; }
    .stat-pill { background: rgba(37,99,235,0.12); border: 1px solid rgba(37,99,235,0.3); border-radius: 12px; padding: 8px 18px; display:inline-block; margin-bottom: 6px; }
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container animate-fade" style="margin-top:40px;">
        <h2 class="text-center" style="margin-bottom:30px; font-weight:bold;">VIEW RESULT PAGE</h2>

        <asp:Repeater ID="rptResults" runat="server">
            <ItemTemplate>
                <div class="result-card row">
                    <div class="col-sm-2 text-center" style="padding-top:10px;">
                        <div class="category-icon"><%# GetCategoryIcon(Eval("Category").ToString()) %></div>
                        <div style="margin-top:8px; color:#94a3b8; font-size:0.85rem;"><%# Eval("Category") %></div>
                    </div>
                    <div class="col-sm-7" style="padding-top:10px;">
                        <h4 style="font-weight:bold; color:#f8fafc;"><%# Eval("ProductName") %></h4>
                        <p style="color:#94a3b8; margin-bottom:6px;"><strong style="color:#f8fafc;">Sold By:</strong> <%# Eval("SoldBy") %></p>
                        <p style="margin-bottom:6px;">
                            <strong>Starting&nbsp;Price:</strong> $<%# Eval("StartPrice", "{0:N2}") %>
                            &nbsp;|&nbsp;
                            <strong style="color:#38bdf8;">Current Bid:</strong> <span style="color:#38bdf8; font-weight:700;">$<%# Eval("CurrentBid", "{0:N2}") %></span>
                        </p>
                        <p style="margin-bottom:6px;">
                            <strong>Highest Bidder:</strong> <span style="color:#facc15;"><%# Eval("HighestBidder") %></span>
                        </p>
                        <span class="stat-pill">🏷️ Total Bids: <strong><%# Eval("BidCount") %></strong></span>
                    </div>
                    <div class="col-sm-3 text-center" style="padding-top:20px;">
                        <%# GetStatusBadge(Eval("TimeRemaining").ToString()) %>
                        <div style="margin-top:14px;">
                            <%# GetBidButton(Eval("ProductId").ToString(), (bool)Eval("IsLoggedIn")) %>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <asp:Label ID="lblError" runat="server" CssClass="text-danger" Visible="false"></asp:Label>
    </div>
</asp:Content>
