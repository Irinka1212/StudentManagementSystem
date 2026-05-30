<%@ Page Title="Teacher Dashboard"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="TeacherDashboard.aspx.cs"
    Inherits="StudentManagementSystem.Teacher.TeacherDashboard" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container"
         style="margin-top:40px;">

        <h1>Teacher Dashboard</h1>

        <hr />

        <div class="row">

            <div class="col-md-4">

                <div class="card p-3 mb-3">

                    <h3>Students</h3>

                    <a href="/Students/StudentList.aspx"
                       class="btn btn-primary">

                        View Students

                    </a>

                </div>

            </div>

            <div class="col-md-4">

                <div class="card p-3 mb-3">

                    <h3>Courses</h3>

                    <a href="/Courses/CourseList.aspx"
                       class="btn btn-primary">

                        View Courses

                    </a>

                </div>

            </div>

            <div class="col-md-4">

                <div class="card p-3 mb-3">

                    <h3>Grades</h3>

                    <a href="/Grades/GradeList.aspx"
                       class="btn btn-primary">

                        View Grades

                    </a>

                </div>

            </div>

        </div>

    </div>

</asp:Content>