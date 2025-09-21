<%@ Page Title="" Language="C#" MasterPageFile="~/master.Master" AutoEventWireup="true" CodeBehind="Residenters.aspx.cs" Inherits="demo.Residenters" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

      <h3>List of Residenters</h3>
  <div class="row g-2 mb-3">
      <div class="col-md-6">
          <input type="text" id="searchInput" class="form-control" placeholder="Search by name, address, phoneNumber..." />
      </div>
      <div class="col-auto">
          <button class="btn btn-outline-secondary btn-sm" id="btn-search">Search</button>
      </div>
  </div>
<asp:GridView ID="GridView2" runat="server"
      AutoGenerateColumns="true"
      CssClass="table table-bordered table-hover"
      HeaderStyle-BackColor="#343a40"
      HeaderStyle-ForeColor="White"
      GridLines="Both"
      DataKeyNames="ResidentID" 
      OnRowEditing="GridView2_RowEditing"
      OnRowUpdating="GridView2_RowUpdating"
      OnRowCancelingEdit="GridView2_RowCancelingEdit">
</asp:GridView>
     <a href="index.aspx" class="btn btn-secondary">Cancel</a>

</asp:Content>
