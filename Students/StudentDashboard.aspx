<%@ Page Title="Student Dashboard"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="StudentDashboard.aspx.cs"
    Inherits="StudentManagementSystem.Student.StudentDashboard" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container"
         style="margin-top:40px;">

        <h1>Student Dashboard</h1>

        <hr />

        <h3>
            Welcome,
            <asp:Label
                ID="LblStudentName"
                runat="server">
            </asp:Label>
        </h3>

        <br />

        <div class="card p-3 mb-4">

            <h4>My Information</h4>

            <hr />

            <p>
                <strong>Faculty Number:</strong>
                <asp:Label
                    ID="LblFacultyNumber"
                    runat="server">
                </asp:Label>
            </p>

            <p>
                <strong>Email:</strong>
                <asp:Label
                    ID="LblEmail"
                    runat="server">
                </asp:Label>
            </p>

            <p>
                <strong>Phone Number:</strong>
                <asp:Label
                    ID="LblPhone"
                    runat="server">
                </asp:Label>
            </p>

        </div>

        <div class="panel panel-info" style="margin-top:30px;">

            <div class="panel-heading">

                <h4 class="panel-title">

                    My Courses

                </h4>

            </div>

            <div class="panel-body">

            <asp:GridView
                ID="GridCourses"
                runat="server"
                CssClass="table table-bordered table-hover"
                AutoGenerateColumns="False">

                <Columns>

                    <asp:BoundField
                        DataField="CourseName"
                        HeaderText="Course" />

                    <asp:BoundField
                        DataField="CourseDurationWeeks"
                        HeaderText="Duration (Weeks)" />

                </Columns>

            </asp:GridView>

            </div>
        </div>

        <div class="card p-3">

            <h4>My Grades</h4>

            <hr />

            <asp:GridView
                ID="GridGrades"
                runat="server"
                CssClass="table table-bordered table-hover"
                AutoGenerateColumns="False">

                <Columns>

                    <asp:BoundField
                        DataField="CourseName"
                        HeaderText="Course" />

                    <asp:BoundField
                        DataField="GradeValue"
                        HeaderText="Grade" />

                    <asp:BoundField
                        DataField="GradeDate"
                        HeaderText="Date"
                        DataFormatString="{0:dd.MM.yyyy}" />

                </Columns>

            </asp:GridView>

        </div>

    </div>

</asp:Content>