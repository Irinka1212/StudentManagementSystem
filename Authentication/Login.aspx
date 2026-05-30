<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="StudentManagementSystem.Admin.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container" style="max-width:500px; margin-top:50px;">
        <h4>Login</h4>
        <hr />
        <div class="form-group">
            <label>Email</label>
            <asp:TextBox
                ID="TxtEmail"
                runat="server"
                CssClass="form-control">
            </asp:TextBox>
        </div>
        <div class="form-group" style="margin-top:15px;">
            <label>Password</label>
            <asp:TextBox
                ID="TxtPassword"
                runat="server"
                TextMode="Password"
                CssClass="form-control">
            </asp:TextBox>
        </div>
        <div style="margin-top:20px;">
            <asp:Button
                ID="BtnLogin"
                runat="server"
                Text="Login"
                CssClass="btn btn-primary"
                OnClick="BtnLogin_Click" />
        </div>
        <div style="margin-top:15px;">
            <asp:Label
                ID="LblMessage"
                runat="server"
                ForeColor="Red">
            </asp:Label>
        </div>
    </div>
</asp:Content>