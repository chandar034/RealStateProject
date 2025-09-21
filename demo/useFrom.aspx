<%@ Page Title="" Language="C#" MasterPageFile="~/master.Master" AutoEventWireup="true" CodeBehind="useFrom.aspx.cs" Inherits="demo.useFrom" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h3>
        Create  New User
    </h3>
     <div class="mb-3">
     <label class="form-label">Uername</label>
     <asp:TextBox ID="name" runat="server" CssClass="form-control" placeholder="Enter User name"></asp:TextBox>
    </div>
     <div class="mb-3">
 <label class="form-label">Password</label>
 <asp:TextBox ID="pass" runat="server" CssClass="form-control" placeholder="Enter User password"></asp:TextBox>
</div>
     <div class="mb-3">
     <label for="ddlRole" class="form-label"> Role</label>
     <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select">
         <asp:ListItem Text="Select type" Value="" />
         <asp:ListItem Text="Admin" Value="1" />
         <asp:ListItem Text="customer" Value="2" />
     </asp:DropDownList>
 </div>
        <div class="mb-3">
    <label for="ddlRole" class="form-label"> Status</label>
    <asp:DropDownList ID="ddlstatus" runat="server" CssClass="form-select">
        <asp:ListItem Text="Select type" Value="" />
        <asp:ListItem Text="Active" Value="1" />
        <asp:ListItem Text="InActive" Value="0" />
    </asp:DropDownList>
</div>
        <%-- <div class="mb-3">
 <label class="form-label">Status</label>
 <asp:TextBox ID="status" runat="server" CssClass="form-control" placeholder="Enter User Status"></asp:TextBox>
</div>
    --%>
    <asp:Button ID="btnSave" runat="server" Text="save" OnClick="btnSave_Click1" />
</asp:Content>
