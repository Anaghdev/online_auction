<%@ Page Title="My Selling Items" Language="C#" MasterPageFile="~/HomeMasterPage.master" AutoEventWireup="true" CodeFile="MySellingPage.aspx.cs" Inherits="MySellingPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
        .grid-header th { background-color: #333; color: white; text-align: center; }
        .grid-row td { text-align: center; vertical-align: middle !important; }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container animate-fade" style="margin-top:40px;">
        <h2 class="text-center" style="margin-bottom:30px; font-weight:bold;">My Selling</h2>
        <div class="table-responsive well" style="background:#fff;">
            <asp:GridView ID="gvMyItems" runat="server" CssClass="table table-bordered table-hover" AutoGenerateColumns="False" EmptyDataText="You have not listed any items for auction." HeaderStyle-CssClass="grid-header" RowStyle-CssClass="grid-row">
                <Columns>
                    <asp:BoundField DataField="ProductId" HeaderText="#" />
                    <asp:BoundField DataField="ProductName" HeaderText="Itemname" />
                    <asp:BoundField DataField="Description" HeaderText="Itemmanufacturer" />
                    <asp:BoundField DataField="Category" HeaderText="Itemcategory" />
                    <asp:BoundField DataField="TimeRemaining" HeaderText="Itemdate" />
                    <asp:BoundField DataField="CurrentBid" HeaderText="Itemprice" DataFormatString="{0:N2}" />
                </Columns>
            </asp:GridView>
        </div>
        <asp:Label ID="lblError" runat="server" CssClass="text-danger" Visible="false"></asp:Label>
    </div>
</asp:Content>
