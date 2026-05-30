<%@ Page Title="Add Grade"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AddGrade.aspx.cs"
    Inherits="StudentManagementSystem.Grades.AddGrade" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container"
         style="max-width:700px; margin-top:40px;">

        <h2>Add Grade</h2>

        <hr />

        <div class="form-group">

            <label>Student *</label>

            <asp:DropDownList
                ID="DdlStudents"
                runat="server"
                CssClass="form-control">
            </asp:DropDownList>

        </div>

        <div class="form-group">

            <label>Course *</label>

            <asp:DropDownList
                ID="DdlCourses"
                runat="server"
                CssClass="form-control">
            </asp:DropDownList>

        </div>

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
                ForeColor="Red"
                Display="Dynamic">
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
                ForeColor="Red"
                Display="Dynamic">
            </asp:RangeValidator>

        </div>

        <br />

        <asp:Button
            ID="BtnAddGrade"
            runat="server"
            Text="Add Grade"
            CssClass="btn btn-primary"
            OnClick="BtnAddGrade_Click" />

        <br /><br />

        <asp:Label
            ID="LblMessage"
            runat="server">
        </asp:Label>

    </div>

</asp:Content>