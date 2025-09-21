<%@ Page Title="" Language="C#" MasterPageFile="~/master.Master" AutoEventWireup="true" 
    CodeBehind="Residents.aspx.cs" Inherits="demo.Residents" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h3>Welcome Resident</h3>

    <div class="mb-3">
        <label class="form-label">Name</label>
        <asp:TextBox ID="txtname" runat="server" CssClass="form-control" placeholder="Enter renter name"></asp:TextBox>
    </div>

    <div class="mb-3">
        <label class="form-label">CNIC</label>
        <asp:TextBox ID="txtnic" runat="server" CssClass="form-control" placeholder="Enter CNIC number"></asp:TextBox>
    </div>

    <div class="mb-3">
        <label class="form-label">Phone Number</label>
        <asp:TextBox ID="txtnumber" runat="server" CssClass="form-control" placeholder="Enter Phone Number"></asp:TextBox>
    </div>

    <div class="mb-3">
        <label class="form-label">Email</label>
        <asp:TextBox ID="txtemail" runat="server" CssClass="form-control" TextMode="Email" placeholder="Enter Email"></asp:TextBox>
    </div>
     <div class="mb-3">
     <label class="form-label">Monthly Rent (PKR)</label>
     <asp:TextBox ID="payment" runat="server" CssClass="form-control" textmode ="Number" placeholder="Enter expected rent"></asp:TextBox>
        </div>

    <div class="mb-3">
        <label class="form-label">Address</label>
        <asp:TextBox ID="txtadress" runat="server" CssClass="form-control" placeholder="Enter Address"></asp:TextBox>
    </div>

    <div class="mb-3">
        <label for="txtMoveIn" class="form-label">Move In Date</label>
        <asp:TextBox ID="txtMoveIn" runat="server" CssClass="form-control " textmode ="Date"></asp:TextBox>
    </div>

    <div class="mb-3">
        <label for="ddlStatus" class="form-label">Status</label>
        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
            <asp:ListItem Text="Active" Value="Active" />
            <asp:ListItem Text="Inactive" Value="Inactive" />
        </asp:DropDownList>
    </div>

    <div class="mt-3">
        <asp:Button ID="savebtn" runat="server" Text="Save" 
            CssClass="btn btn-primary" OnClick ="savebtn_Click" />
          <a href="index.aspx" class="btn btn-secondary">Cancel</a>

    </div>

</asp:Content>
