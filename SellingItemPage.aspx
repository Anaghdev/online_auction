<%@ Page Title="Sell Item" Language="C#" MasterPageFile="~/HomeMasterPage.master" AutoEventWireup="true" CodeFile="SellingItemPage.aspx.cs" Inherits="SellingItemPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container animate-fade" style="margin-top:40px;">
        <div class="col-sm-8 col-sm-offset-2 well">
            <h2 class="text-center" style="margin-bottom:20px;">Selling For Auction</h2>
            <div class="form-group row">
                <label class="col-sm-4 control-label text-right">Name of Item :</label>
                <div class="col-sm-8">
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Enter name of item"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName" ErrorMessage="Required" CssClass="text-danger"></asp:RequiredFieldValidator>
                </div>
            </div>
            <div class="form-group row">
                <label class="col-sm-4 control-label text-right">Name of manufacturer :</label>
                <div class="col-sm-8">
                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" placeholder="Enter name of manufacturer..."></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvDesc" runat="server" ControlToValidate="txtDescription" ErrorMessage="Required" CssClass="text-danger"></asp:RequiredFieldValidator>
                </div>
            </div>
            <div class="form-group row">
                <label class="col-sm-4 control-label text-right">Item category:></label>
                <div class="col-sm-8">
                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Antique" Value="Antique"></asp:ListItem>
                        <asp:ListItem Text="Watches" Value="Watches"></asp:ListItem>
                        <asp:ListItem Text="Cars" Value="Cars"></asp:ListItem>
                        <asp:ListItem Text="Collectibles" Value="Collectibles"></asp:ListItem>
                        <asp:ListItem Text="Tech" Value="Tech"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <div class="form-group row">
                <label class="col-sm-4 control-label text-right">Upload image:></label>
                <div class="col-sm-8">
                    <asp:FileUpload ID="fileImage" runat="server" CssClass="form-control" />
                </div>
            </div>
            <div class="form-group row">
                <label class="col-sm-4 control-label text-right">Starting Price of Item :</label>
                <div class="col-sm-8">
                    <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPrice" runat="server" ControlToValidate="txtPrice" ErrorMessage="Required" CssClass="text-danger"></asp:RequiredFieldValidator>
                </div>
            </div>
            <div class="form-group row">
                <label class="col-sm-4 control-label text-right">Last Date of Item :</label>
                <div class="col-sm-8">
                    <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" placeholder="dd-mm-yyyy"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvDate" runat="server" ControlToValidate="txtDate" ErrorMessage="Required" CssClass="text-danger"></asp:RequiredFieldValidator>
                </div>
            </div>
            <div class="form-group text-center" style="margin-top:20px;">
                <asp:Button ID="btnSubmit" runat="server" Text="OK" CssClass="btn btn-success btn-lg" OnClick="btnSubmit_Click" style="width:150px;"/>
            </div>
            <div class="text-center">
                <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-info" Visible="false"></asp:Label>
            </div>
        </div>
    </div>
</asp:Content>
