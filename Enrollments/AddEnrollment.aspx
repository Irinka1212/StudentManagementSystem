<%@ Page Title="Enroll Student" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddEnrollment.aspx.cs" Inherits="StudentManagementSystem.Enrollments.AddEnrollment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container" style="max-width:700px; margin-top:40px;">
        <h2>Enroll Student</h2>
        <hr />
        <div class="form-group">
            <label>Student *</label>
            <asp:DropDownList
                ID="DdlStudents"
                runat="server"
                CssClass="form-control">
            </asp:DropDownList>
            <asp:RequiredFieldValidator
                ID="RfvStudent"
                runat="server"
                InitialValue=""
                ControlToValidate="DdlStudents"
                ErrorMessage="Student is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>
        </div>
        <div class="form-group">
            <label>Course *</label>
            <asp:DropDownList
                ID="DdlCourses"
                runat="server"
                CssClass="form-control">
            </asp:DropDownList>
            <asp:RequiredFieldValidator
                ID="RfvCourse"
                runat="server"
                InitialValue=""
                ControlToValidate="DdlCourses"
                ErrorMessage="Course is required."
                ForeColor="Red">
            </asp:RequiredFieldValidator>
        </div>
        <br />
        <asp:Button
            ID="BtnEnroll"
            runat="server"
            Text="Enroll"
            CssClass="btn btn-primary"
            OnClick="BtnEnroll_Click" />
        <br /><br />
        <asp:Label
            ID="LblMessage"
            runat="server">
        </asp:Label>
    </div>
</asp:Content>