<%@ Page Title="Add Student"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AddStudent.aspx.cs"
    Inherits="StudentManagementSystem.Students.AddStudent" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container"
         style="max-width:700px; margin-top:40px;">

        <h2>Add Student</h2>

        <hr />

        <div class="form-group">

            <label>Faculty Number *</label>

            <asp:TextBox
                ID="TxtFacultyNumber"
                runat="server"
                CssClass="form-control"
                autocomplete="off">
            </asp:TextBox>

            <asp:RequiredFieldValidator
                ID="RfvFacultyNumber"
                runat="server"
                ControlToValidate="TxtFacultyNumber"
                ErrorMessage="Faculty Number is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>

        </div>

        <div class="form-group">

            <label>First Name *</label>

            <asp:TextBox
                ID="TxtFirstName"
                runat="server"
                CssClass="form-control">
            </asp:TextBox>

            <asp:RequiredFieldValidator
                ID="RfvFirstName"
                runat="server"
                ControlToValidate="TxtFirstName"
                ErrorMessage="First Name is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>

        </div>

        <div class="form-group">

            <label>Last Name *</label>

            <asp:TextBox
                ID="TxtLastName"
                runat="server"
                CssClass="form-control">
            </asp:TextBox>

            <asp:RequiredFieldValidator
                ID="RfvLastName"
                runat="server"
                ControlToValidate="TxtLastName"
                ErrorMessage="Last Name is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>

        </div>

        <div class="form-group">

            <label>Email *</label>

            <asp:TextBox
                ID="TxtEmail"
                runat="server"
                CssClass="form-control"
                TextMode="Email"
                autocomplete="off">
            </asp:TextBox>

            <asp:RequiredFieldValidator
                ID="RfvEmail"
                runat="server"
                ControlToValidate="TxtEmail"
                ErrorMessage="Email is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>

            <br />

            <asp:RegularExpressionValidator
                ID="RevEmail"
                runat="server"
                ControlToValidate="TxtEmail"
                ValidationExpression="\w+([-.+']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                ErrorMessage="Invalid email format."
                ForeColor="Red">
            </asp:RegularExpressionValidator>

        </div>

        <div class="form-group">

            <label>Phone Number</label>

            <asp:TextBox
                ID="TxtPhoneNumber"
                runat="server"
                CssClass="form-control">
            </asp:TextBox>

        </div>

        <div class="form-group">

            <label>EGN *</label>

            <asp:TextBox
                ID="TxtEGN"
                runat="server"
                CssClass="form-control"
                MaxLength="10">
            </asp:TextBox>

            <asp:RequiredFieldValidator
                ID="RfvEGN"
                runat="server"
                ControlToValidate="TxtEGN"
                ErrorMessage="EGN is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>

            <br />

            <asp:RegularExpressionValidator
                ID="RevEGN"
                runat="server"
                ControlToValidate="TxtEGN"
                ValidationExpression="^\d{10}$"
                ErrorMessage="EGN must contain exactly 10 digits."
                ForeColor="Red">
            </asp:RegularExpressionValidator>

        </div>

        <div class="form-group">

            <label>Password *</label>

            <asp:TextBox
                ID="TxtPassword"
                runat="server"
                TextMode="Password"
                CssClass="form-control"
                autocomplete="new-password">
            </asp:TextBox>

            <asp:RequiredFieldValidator
                ID="RfvPassword"
                runat="server"
                ControlToValidate="TxtPassword"
                ErrorMessage="Password is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>

        </div>

        <br />

        <asp:Button
            ID="BtnAddStudent"
            runat="server"
            Text="Add Student"
            CssClass="btn btn-primary"
            OnClick="BtnAddStudent_Click" />

        <br /><br />

        <asp:Label
            ID="LblMessage"
            runat="server">
        </asp:Label>

    </div>

</asp:Content>