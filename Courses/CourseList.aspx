<%@ Page Title="Courses"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="CourseList.aspx.cs"
    Inherits="StudentManagementSystem.Courses.CourseList" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container"
         style="margin-top:40px;">

        <div class="row">

            <div class="col-md-6">

                <h2>Courses</h2>

            </div>

            <div class="col-md-6 text-right">

                <% if (Session["UserRole"] != null &&
                       Session["UserRole"].ToString() == "Admin")
                   { %>

                    <a href="AddCourse.aspx"
                       class="btn btn-primary">

                        Add Course

                    </a>

                <% } %>

            </div>

        </div>

        <hr />

        <asp:GridView
            ID="GridCourses"
            runat="server"
            CssClass="table table-bordered table-hover"
            AutoGenerateColumns="False"
            DataKeyNames="CourseId"
            EmptyDataText="No courses found."
            OnRowCommand="GridCourses_RowCommand">

            <Columns>

                <asp:BoundField
                    DataField="CourseName"
                    HeaderText="Course Name" />

                <asp:BoundField
                    DataField="CourseDescription"
                    HeaderText="Description" />

                <asp:BoundField
                    DataField="TeacherName"
                    HeaderText="Teacher" />

                <asp:BoundField
                    DataField="CourseDurationWeeks"
                    HeaderText="Duration (Weeks)" />

                <asp:TemplateField HeaderText="Actions">

                    <ItemTemplate>

                        <% if (Session["UserRole"] != null &&
                               Session["UserRole"].ToString() == "Admin")
                           { %>

                            <a href='EditCourse.aspx?id=<%# Eval("CourseId") %>'
                               class="btn btn-warning btn-sm">

                                Edit

                            </a>

                            <asp:Button
                                ID="BtnDelete"
                                runat="server"
                                Text="Delete"
                                CssClass="btn btn-danger btn-sm"
                                CommandName="DeleteCourse"
                                CommandArgument='<%# Eval("CourseId") %>'
                                OnClientClick="return confirm('Are you sure you want to delete this course?');" />

                        <% }
                           else
                           { %>

                            <span class="text-muted">

                                View Only

                            </span>

                        <% } %>

                    </ItemTemplate>

                </asp:TemplateField>

            </Columns>

        </asp:GridView>

        <br />

        <asp:Label
            ID="LblMessage"
            runat="server">
        </asp:Label>

    </div>

</asp:Content>