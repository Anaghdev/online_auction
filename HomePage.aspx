<%@ Page Title="Home" Language="C#" MasterPageFile="~/HomeMasterPage.master" AutoEventWireup="true" CodeFile="HomePage.aspx.cs" Inherits="HomePage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container text-center">
        <h1>Welcome <asp:Label ID="lbluser" runat="server" Text=""></asp:Label></h1>
        <br/>
        <div class="row">
            <div class="col-sm-12">
                <a href="#">
                    <center>
                        <img src="Pictures/user.png" class="img-responsive" style="width: 30%" alt="Image"/>
                    </center>
                </a>
                <br />
                <p>Welcome to the legacy ASP.NET Online Auction Project.</p>
            </div>
        </div>
    </div>
</asp:Content>
