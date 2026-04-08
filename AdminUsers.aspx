<%@ Page Title="Admin - Users" Language="C#" MasterPageFile="~/HomeMasterPage.master" AutoEventWireup="true" CodeFile="AdminUsers.aspx.cs" Inherits="AdminUsers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container animate-fade" style="margin-top:40px;">
        <h2 class="text-center text-danger" style="margin-bottom:30px; font-weight:bold;">User</h2>
        <div class="table-responsive well" style="background:#fff;">
            <asp:GridView ID="gvUsers" runat="server" CssClass="table table-bordered table-striped table-hover" AutoGenerateColumns="True" EmptyDataText="No users found.">
            </asp:GridView>
        </div>
        <asp:Label ID="lblError" runat="server" CssClass="text-danger" Visible="false"></asp:Label>
    </div>
</asp:Content>
