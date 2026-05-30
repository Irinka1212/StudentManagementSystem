<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="StudentManagementSystem.Admin.AdminDashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <h2>Admin Dashboard</h2>
        <hr />
        <div class="row">
            <div class="col-md-3">
                <div class="panel panel-primary">
                    <div class="panel-heading">
                        Students
                    </div>
                    <div class="panel-body">
                        Manage students
                        <br /><br />
                        <a href="/Students/AddStudent.aspx"
                           class="btn btn-primary">
                            Add Student
                        </a>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="panel panel-success">
                    <div class="panel-heading">
                        Teachers
                    </div>
                    <div class="panel-body">
                        Manage teachers
                        <br /><br />
                        <a href="/Teachers/AddTeacher.aspx"
                           class="btn btn-success">
                            Add Teacher
                        </a>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="panel panel-info">
                    <div class="panel-heading">
                        Courses
                    </div>
                    <div class="panel-body">
                        Manage courses
                        <br /><br />
                        <a href="/Courses/AddCourse.aspx"
                           class="btn btn-info">
                            Add Course
                        </a>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="panel panel-warning">
                    <div class="panel-heading">
                        Grades
                    </div>
                    <div class="panel-body">
                        Manage grades
                        <br /><br />
                        <a href="/Grades/AddGrade.aspx"
                           class="btn btn-warning">
                            Add Grade
                        </a>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="panel panel-danger">
                    <div class="panel-heading">
                        Enrollments
                    </div>
                    <div class="panel-body">
                        Manage enrollments
                        <br /><br />
                        <a href="/Enrollments/AddEnrollment.aspx"
                           class="btn btn-danger">
                            Add Enrollment
                        </a>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>