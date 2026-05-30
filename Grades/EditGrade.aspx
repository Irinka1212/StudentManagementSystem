<%@ Page Title="Edit Grade"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="EditGrade.aspx.cs"
    Inherits="StudentManagementSystem.Grades.EditGrade" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container"
         style="max-width:700px; margin-top:40px;">

        <h2>Edit Grade</h2>

        <hr />

        <div class="form-group">

            <label>Grade *</label>

            <asp:TextBox
                ID="TxtGrade"
                runat="server"
                CssClass="form-control">
            </asp:TextBox>

            <asp:RequiredFieldValidator
                ID="RfvGrade"
                runat="server"
                ControlToValidate="TxtGrade"
                ErrorMessage="Grade is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>

            <br />

            <asp:RangeValidator
                ID="RangeValidator1"
                runat="server"
                ControlToValidate="TxtGrade"
                MinimumValue="2.00"
                MaximumValue="6.00"
                Type="Double"
                ErrorMessage="Grade must be between 2.00 and 6.00."
                ForeColor="Red">
            </asp:RangeValidator>

        </div>

        <br />

        <asp:Button
            ID="BtnUpdateGrade"
            runat="server"
            Text="Update Grade"
            CssClass="btn btn-warning"
            OnClick="BtnUpdateGrade_Click" />

        <br /><br />

        <asp:Label
            ID="LblMessage"
            runat="server">
        </asp:Label>

    </div>

</asp:Content>