<%@ Page Title="Edit Course"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="EditCourse.aspx.cs"
    Inherits="StudentManagementSystem.Courses.EditCourse" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container"
         style="max-width:700px; margin-top:40px;">

        <h2>Edit Course</h2>

        <hr />

        <div class="form-group">

            <label>Course Name *</label>

            <asp:TextBox
                ID="TxtCourseName"
                runat="server"
                CssClass="form-control">
            </asp:TextBox>

        </div>

        <div class="form-group">

            <label>Description</label>

            <asp:TextBox
                ID="TxtDescription"
                runat="server"
                CssClass="form-control"
                TextMode="MultiLine"
                Rows="4">
            </asp:TextBox>

        </div>

        <div class="form-group">

            <label>Teacher *</label>

            <asp:DropDownList
                ID="DdlTeachers"
                runat="server"
                CssClass="form-control">
            </asp:DropDownList>

        </div>

        <div class="form-group">

            <label>Duration (Weeks) *</label>

            <asp:TextBox
                ID="TxtDuration"
                runat="server"
                CssClass="form-control">
            </asp:TextBox>

        </div>

        <br />

        <asp:Button
            ID="BtnUpdateCourse"
            runat="server"
            Text="Update Course"
            CssClass="btn btn-warning"
            OnClick="BtnUpdateCourse_Click" />

        <br /><br />

        <asp:Label
            ID="LblMessage"
            runat="server">
        </asp:Label>

    </div>

</asp:Content>