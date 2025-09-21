<%@ Page Title="" Language="C#" MasterPageFile="~/master.Master" AutoEventWireup="true"
    CodeFile="AddProperty.aspx.cs" Inherits="demo.AddProperty" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="mb-3">
        <label class="form-label">Property Name</label>
        <asp:TextBox ID="Pname" runat="server" CssClass="form-control" placeholder="Enter property name"></asp:TextBox>

        <label class="form-label">Owner Name</label>
        <asp:TextBox ID="ownername" runat="server" CssClass="form-control"  placeholder="Enter owner name"></asp:TextBox>
    </div>

    <div class="mb-3">
        <label class="form-label">Monthly Rent (PKR)</label>
        <asp:TextBox ID="rtn" runat="server" CssClass="form-control" textmode ="Number" placeholder="Enter expected rent"></asp:TextBox>
    </div>

    <div class="mb-3">
        <label for="ddlPropertyType" class="form-label">Property Type</label>
        <asp:DropDownList ID="ddlPropertyType" runat="server" CssClass="form-select">
            <asp:ListItem Text="Select type" Value="" />
            <asp:ListItem Text="House" Value="House" />
            <asp:ListItem Text="Apartment" Value="Apartment" />
            <asp:ListItem Text="Shop" Value="Shop" />
            <asp:ListItem Text="Office" Value="Office" />
        </asp:DropDownList>
    </div>

    <div class="mb-3">
        <label class="form-label">Address</label>
        <asp:TextBox ID="Padress" runat="server" CssClass="form-control" placeholder="Enter Property Address"></asp:TextBox>
    </div>

    <div class="mb-3">
        <label class="form-label">Property Image</label>
        <asp:FileUpload ID="fileUploadImage" runat="server" CssClass="form-control" />
    </div>

    <div class="mb-3">
        <label class="form-label">Description</label>
        <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine"
            CssClass="form-control" Columns="10" Rows="4" placeholder="Write a short description"></asp:TextBox>
    </div>

    <asp:DropDownList ID="Pstatus" runat="server" CssClass="form-select">
        <asp:ListItem Text="Select Status" Value="" />
        <asp:ListItem Text="Available" Value="Available" />
        <asp:ListItem Text="Occupied" Value="Occupied" />
    </asp:DropDownList>


    <asp:Button ID="save" runat="server" Text="save Property" OnClick="save_Click" CssClass="btn btn-primary" />

          <a href="index.aspx" class="btn btn-secondary">Cancel</a>
           

</asp:Content>
