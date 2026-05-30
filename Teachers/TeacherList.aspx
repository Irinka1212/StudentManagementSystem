<%@ Page Title="Teachers"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="TeacherList.aspx.cs"
    Inherits="StudentManagementSystem.Teachers.TeacherList" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container"
         style="margin-top:40px;">

        <div class="d-flex justify-content-between align-items-center">

            <h2>Teachers</h2>

            <a href="AddTeacher.aspx"
               class="btn btn-primary">

                Add Teacher

            </a>

        </div>

        <hr />

        <asp:GridView
    ID="GridTeachers"
    runat="server"
    CssClass="table table-bordered table-hover"
    AutoGenerateColumns="False"
    DataKeyNames="TeacherId"
    OnRowCommand="GridTeachers_RowCommand">

    <Columns>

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
            DataField="Qualification"
            HeaderText="Qualification" />

        <asp:TemplateField HeaderText="Actions">

            <ItemTemplate>

                <a href='EditTeacher.aspx?id=<%# Eval("TeacherId") %>'
                   class="btn btn-warning btn-sm">

                    Edit

                </a>

                <asp:Button
                    ID="BtnDelete"
                    runat="server"
                    Text="Delete"
                    CssClass="btn btn-danger btn-sm"
                    CommandName="DeleteTeacher"
                    CommandArgument='<%# Eval("TeacherId") %>'
                    OnClientClick="return confirm('Are you sure you want to delete this teacher?');" />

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