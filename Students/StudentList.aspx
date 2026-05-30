<%@ Page Title="Students"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="StudentList.aspx.cs"
    Inherits="StudentManagementSystem.Students.StudentList" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container"
         style="margin-top:40px;">

        <div class="row">

            <div class="col-md-6">

                <h2>Students</h2>

            </div>

            <div class="col-md-6 text-right">

                <% if (Session["UserRole"] != null &&
                       Session["UserRole"].ToString() == "Admin")
                   { %>

                    <a href="AddStudent.aspx"
                       class="btn btn-primary">

                        Add Student

                    </a>

                <% } %>

            </div>

        </div>

        <hr />

        <div class="row"
             style="margin-bottom:20px;">

            <div class="col-md-6">

                <div class="input-group">

                    <asp:TextBox
                        ID="TxtSearch"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Search by faculty number, first name or last name">
                    </asp:TextBox>

                    <span class="input-group-btn">

                        <asp:Button
                            ID="BtnSearch"
                            runat="server"
                            Text="Search"
                            CssClass="btn btn-primary"
                            OnClick="BtnSearch_Click" />

                    </span>

                </div>

            </div>

        </div>

        <asp:GridView
            ID="GridStudents"
            runat="server"
            CssClass="table table-bordered table-hover"
            AutoGenerateColumns="False"
            DataKeyNames="StudentId"
            EmptyDataText="No students found."
            OnRowCommand="GridStudents_RowCommand">

            <Columns>

                <asp:BoundField
                    DataField="FacultyNumber"
                    HeaderText="Faculty Number" />

                <asp:BoundField
                    DataField="FirstName"
                    HeaderText="First Name" />

                <asp:BoundField
                    DataField="LastName"
                    HeaderText="Last Name" />

                <asp:BoundField
                    DataField="Email"
                    HeaderText="Email" />

                <asp:BoundField
                    DataField="PhoneNumber"
                    HeaderText="Phone Number" />

                <asp:BoundField
                    DataField="EGN"
                    HeaderText="EGN" />

                <asp:BoundField
                    DataField="Courses"
                    HeaderText="Courses" />

                <asp:TemplateField HeaderText="Actions">

                    <ItemTemplate>

                        <% if (Session["UserRole"] != null &&
                               Session["UserRole"].ToString() == "Admin")
                           { %>

                            <a href='EditStudent.aspx?id=<%# Eval("StudentId") %>'
                               class="btn btn-warning btn-sm">

                                Edit

                            </a>

                            <asp:Button
                                ID="BtnDelete"
                                runat="server"
                                Text="Delete"
                                CssClass="btn btn-danger btn-sm"
                                CommandName="DeleteStudent"
                                CommandArgument='<%# Eval("StudentId") %>'
                                OnClientClick="return confirm('Are you sure you want to delete this student?');" />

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