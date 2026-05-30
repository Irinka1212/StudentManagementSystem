<%@ Page Title="Grades"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="GradeList.aspx.cs"
    Inherits="StudentManagementSystem.Grades.GradeList" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container"
         style="margin-top:40px;">

        <div class="d-flex justify-content-between align-items-center">

            <h2>Grades</h2>

            <a href="AddGrade.aspx"
               class="btn btn-primary">

                Add Grade

            </a>

        </div>

        <hr />

        <asp:GridView
            ID="GridGrades"
            runat="server"
            CssClass="table table-bordered table-hover"
            AutoGenerateColumns="False"
            DataKeyNames="GradeId"
            OnRowCommand="GridGrades_RowCommand">

            <Columns>

                <asp:BoundField
                    DataField="FacultyNumber"
                    HeaderText="Faculty Number" />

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

                <asp:TemplateField HeaderText="Actions">

                    <ItemTemplate>

                        <a href='EditGrade.aspx?id=<%# Eval("GradeId") %>'
                           class="btn btn-warning btn-sm">

                            Edit

                        </a>

                        <asp:Button
                            ID="BtnDelete"
                            runat="server"
                            Text="Delete"
                            CssClass="btn btn-danger btn-sm"
                            CommandName="DeleteGrade"
                            CommandArgument='<%# Eval("GradeId") %>'
                            OnClientClick="return confirm('Are you sure you want to delete this grade?');" />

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