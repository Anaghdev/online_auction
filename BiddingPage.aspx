<%@ Page Title="Bid on Item" Language="C#" MasterPageFile="~/HomeMasterPage.master" AutoEventWireup="true" CodeFile="BiddingPage.aspx.cs" Inherits="BiddingPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container animate-fade" style="margin-top:40px;">
        <div class="col-sm-8 col-sm-offset-2 well">
            <h2 class="text-center" style="margin-bottom:20px; font-weight:bold; text-transform:uppercase;">
                <asp:Label ID="lblProductName" runat="server"></asp:Label>
            </h2>
            <hr />
            <div class="row">
                <div class="col-sm-6 text-center">
                    <img src="https://via.placeholder.com/300x250?text=Auction+Item" alt="Item Image" class="img-thumbnail" />
                </div>
                <div class="col-sm-6">
                    <p><strong>Item manufacturer :</strong> <asp:Label ID="lblManufacturer" runat="server"></asp:Label></p>
                    <p><strong>CURRENT PRICE: </strong> <span class="text-warning" style="font-size:1.4em; font-weight:bold;"><asp:Label ID="lblPrice" runat="server"></asp:Label></span></p>
                    <p><strong>category :</strong> <asp:Label ID="lblCategory" runat="server"></asp:Label></p>
                    
                    <div class="form-group" style="margin-top:20px;">
                        <asp:TextBox ID="txtBidAmount" runat="server" CssClass="form-control" placeholder="Enter Your Amount" TextMode="Number"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvBid" runat="server" ControlToValidate="txtBidAmount" ErrorMessage="Bid amount is required" CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                    </div>
                    <asp:Button ID="btnBidNow" runat="server" Text="Bid Now" CssClass="btn btn-warning btn-block" OnClick="btnBidNow_Click" />
                    
                    <div style="margin-top:15px;">
                        <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-info" Visible="false"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
