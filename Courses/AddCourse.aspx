<%@ Page Title="Add Course"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AddCourse.aspx.cs"
    Inherits="StudentManagementSystem.Courses.AddCourse" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container"
         style="max-width:700px; margin-top:40px;">

        <h2>Add Course</h2>

        <hr />

        <div class="form-group">

            <label>Course Name *</label>

            <asp:TextBox
                ID="TxtCourseName"
                runat="server"
                CssClass="form-control">
            </asp:TextBox>

            <asp:RequiredFieldValidator
                ID="RfvCourseName"
                runat="server"
                ControlToValidate="TxtCourseName"
                ErrorMessage="Course name is required."
                ForeColor="Red"
                Display="Dynamic">
            </asp:RequiredFieldValidator>

        </div>

        <div class="form-group">

            <label>Description</label>

            <asp:TextBox
                ID="TxtDescription"
                runat="server"
                TextMode="MultiLine"
                Rows="4"
                CssClass="form-control">
            </asp:TextBox>

        </div>

        <div class="form-group">

            <label>Teacher *</label>

            <asp:DropDownList
                ID="DdlTeachers"
                runat="server"
                CssClass="form-control">
            </asp:DropDownList>

            <asp:RequiredFieldValidator
                ID="RfvTeacher"
                runat="server"
                ControlToValidate="DdlTeachers"
                InitialValue=""
                ErrorMessage="Teacher is required."
                ForeColor="Red"
                Display="Dynamic">
            </asp:RequiredFieldValidator>

        </div>

        <div class="form-group">

            <label>Duration (Weeks) *</label>

            <asp:TextBox
                ID="TxtDuration"
                runat="server"
                CssClass="form-control">
            </asp:TextBox>

            <asp:RequiredFieldValidator
                ID="RfvDuration"
                runat="server"
                ControlToValidate="TxtDuration"
                ErrorMessage="Duration is required."
                ForeColor="Red"
                Display="Dynamic">
            </asp:RequiredFieldValidator>

            <br />

            <asp:RegularExpressionValidator
                ID="RevDuration"
                runat="server"
                ControlToValidate="TxtDuration"
                ValidationExpression="^\d+$"
                ErrorMessage="Duration must be numeric."
                ForeColor="Red"
                Display="Dynamic">
            </asp:RegularExpressionValidator>

            <br />

            <asp:RangeValidator
                ID="RangeDuration"
                runat="server"
                ControlToValidate="TxtDuration"
                MinimumValue="1"
                MaximumValue="52"
                Type="Integer"
                ErrorMessage="Duration must be between 1 and 52 weeks."
                ForeColor="Red"
                Display="Dynamic">
            </asp:RangeValidator>

        </div>

        <br />

        <asp:Button
            ID="BtnAddCourse"
            runat="server"
            Text="Add Course"
            CssClass="btn btn-primary"
            OnClick="BtnAddCourse_Click" />

        <br /><br />

        <asp:Label
            ID="LblMessage"
            runat="server">
        </asp:Label>

    </div>

</asp:Content>