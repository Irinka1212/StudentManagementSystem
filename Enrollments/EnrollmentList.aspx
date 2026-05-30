<%@ Page Title="Enrollments" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EnrollmentList.aspx.cs" Inherits="StudentManagementSystem.Enrollments.EnrollmentList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container" style="margin-top:40px;">
        <div class="d-flex justify-content-between align-items-center">
            <h2>Enrollments</h2>
            <a href="AddEnrollment.aspx"
               class="btn btn-primary">
                Enroll Student
            </a>
        </div>
        <hr />
        <asp:GridView
            ID="GridEnrollments"
            runat="server"
            CssClass="table table-bordered table-hover"
            AutoGenerateColumns="False"
            DataKeyNames="EnrollmentId"
            OnRowCommand="GridEnrollments_RowCommand">
            <Columns>
                <asp:BoundField
                    DataField="StudentName"
                    HeaderText="Student" />
                <asp:BoundField
                    DataField="CourseName"
                    HeaderText="Course" />
                <asp:BoundField
                    DataField="EnrollmentDate"
                    HeaderText="Enrollment Date"
                    DataFormatString="{0:dd.MM.yyyy}" />
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:Button
                            ID="BtnDelete"
                            runat="server"
                            Text="Delete"
                            CssClass="btn btn-danger btn-sm"
                            CommandName="DeleteEnrollment"
                            CommandArgument='<%# Eval("EnrollmentId") %>'
                            OnClientClick="return confirm('Are you sure you want to remove this enrollment?');" />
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