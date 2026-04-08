<%@ Page Title="Browse Auctions" Language="C#" MasterPageFile="~/HomeMasterPage.master" AutoEventWireup="true" CodeFile="ProductsPage.aspx.cs" Inherits="ProductsPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
        .product-card {
            margin-bottom: 30px;
            transition: transform 0.3s ease;
        }
        .product-card:hover {
            transform: translateY(-10px);
        }
        .price-tag {
            font-size: 1.5rem;
            font-weight: 700;
            color: var(--accent);
        }
        .timer {
            font-size: 0.9rem;
            color: var(--text-muted);
            margin-bottom: 1rem;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container">
        <div class="row animate-fade">
            <div class="col-sm-12 text-center">
                <h1>Explore Premium Auctions</h1>
                <p class="text-muted">Discover rare items and exclusive collectibles from around the world.</p>
            </div>
        </div>

        <!-- Filter Bar -->
        <div class="well animate-fade" style="margin-top: 2rem; padding: 2rem;">
            <div class="row">
                <div class="col-md-6 col-sm-12">
                    <div class="form-group">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search by item name..." OnTextChanged="txtSearch_TextChanged" AutoPostBack="true"></asp:TextBox>
                    </div>
                </div>
                <div class="col-md-3 col-sm-6">
                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                        <asp:ListItem Text="All Categories" Value="All"></asp:ListItem>
                        <asp:ListItem Text="Luxury Watches" Value="Watches"></asp:ListItem>
                        <asp:ListItem Text="Classic Cars" Value="Cars"></asp:ListItem>
                        <asp:ListItem Text="Collectibles" Value="Collectibles"></asp:ListItem>
                        <asp:ListItem Text="Tech Gear" Value="Tech"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="col-md-3 col-sm-6">
                    <asp:Button ID="btnSearch" runat="server" Text="Filter Result" CssClass="btn btn-primary btn-block" />
                </div>
            </div>
        </div>

        <div class="row" style="margin-top: 3rem;">
            <asp:Repeater ID="rptProducts" runat="server">
                <ItemTemplate>
                    <div class="col-md-4 col-sm-6 animate-fade">
                        <div class="well product-card">
                            <div class="text-center">
                                <span class="label label-info"><%# Eval("Category") %></span>
                                <h3 style="margin-top: 15px;"><%# Eval("ProductName") %></h3>
                                <hr style="border-color: rgba(255,255,255,0.1)"/>
                                <p class="text-muted" style="min-height: 50px;"><%# Eval("Description") %></p>
                                <div class="price-tag">$<%# Eval("CurrentBid") %></div>
                                <div class="timer">Ends In: <%# Eval("TimeRemaining") %></div>
                                <a href='BiddingPage.aspx?id=<%# Eval("ProductId") %>' class="btn btn-primary btn-block">Place Bid Now</a>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <div class="text-center">
            <asp:Label ID="lblDBMessage" runat="server" CssClass="alert alert-danger" Visible="false"></asp:Label>
        </div>
    </div>
</asp:Content>
