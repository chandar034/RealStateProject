<%@ Page Title="" Language="C#" MasterPageFile="~/master.Master" AutoEventWireup="true" CodeBehind="properties.aspx.cs" Inherits="demo.properties" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h3>List of Properties</h3>
    <div class="row g-2 mb-3">
        <div class="col-md-6">
            <input type="text" id="searchInput" class="form-control" placeholder="Search by title, address, owner..." />
        </div>
        <div class="col-auto">
            <button class="btn btn-outline-secondary btn-sm" id="btn-search">Search</button>
        </div>
    </div>

     <asp:GridView ID="GridView1" runat="server"
    AutoGenerateColumns="False"
    CssClass="table table-bordered table-hover"
    HeaderStyle-BackColor="#343a40"
    HeaderStyle-ForeColor="White"
    GridLines="Both"
    DataKeyNames="id"
    OnRowEditing="GridView1_RowEditing"
    OnRowUpdating="GridView1_RowUpdating"
    OnRowCancelingEdit="GridView1_RowCancelingEdit">
   

    <Columns>
        <asp:BoundField DataField="id" HeaderText="ID" ReadOnly="True" />
        <asp:BoundField DataField="Pname" HeaderText="Property Name" />
        <asp:BoundField DataField="ownername" HeaderText="Owner Name" />
        <asp:BoundField DataField="Pstatus" HeaderText="Status" />
        <asp:CommandField ShowEditButton="True" />
    </Columns>
          

</asp:GridView>
          
  <a href="index.aspx" class="btn btn-secondary">Cancel</a>
     <a href="addProperty.aspx" class="btn btn-secondary">Add New Property</a>

 
</asp:Content>
