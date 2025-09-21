<%@ Page Title="" Language="C#" MasterPageFile="~/master.Master" AutoEventWireup="true" CodeBehind="user.aspx.cs" Inherits="demo.user" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Welcome Users</h2>
    <div class="row g-2 mb-3">
    <div class="col-md-6">
        <input type="text" id="searchInput" class="form-control" placeholder="Search by title, address, owner..." />
    </div>
    <div class="col-auto">
        <button class="btn btn-outline-secondary btn-sm" id="btn-search">Search</button>
    </div>
</div>

<asp:GridView ID="GridView2" runat="server" 
    AutoGenerateColumns="False" 
    DataKeyNames="userID"
    CssClass="table table-bordered table-hover"
    HeaderStyle-BackColor="#343a40"
    HeaderStyle-ForeColor="White"
    GridLines="Both"
    OnRowCommand="GridView2_RowCommand"
    OnRowEditing="GridView2_RowEditing"
    OnRowUpdating="GridView2_RowUpdating"
    OnRowCancelingEdit="GridView2_RowCancelingEdit">

    <Columns>
        <asp:BoundField DataField="userID" HeaderText="User ID" ReadOnly="True" />
        <asp:TemplateField HeaderText="Username">
          <ItemTemplate>
        <%# Eval("username") %>
        </ItemTemplate>
    <EditItemTemplate>
        <asp:TextBox ID="txtUsername" runat="server" Text='<%# Bind("username") %>' CssClass="form-control" />
    </EditItemTemplate>
</asp:TemplateField>
  
        <asp:TemplateField HeaderText="Status">
            <ItemTemplate>
                <asp:LinkButton ID="btnToggle" runat="server"
                    CommandName="ToggleStatus"
                    CommandArgument='<%# Eval("userID") + "|" + Eval("Status") %>'
                    CssClass='<%# Eval("Status").ToString() == "1" ? "btn btn-success" : "btn btn-danger" %>'
                    Text='<%# Eval("Status").ToString() == "1" ? "Active" : "Inactive" %>'>
                </asp:LinkButton>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:CommandField ShowEditButton="True" />
     <%--   <asp:CommandField ShowSelectButton="True" SelectText="View" />--%>

    </Columns>
    
</asp:GridView>
    <a href="useFrom.aspx" class="btn btn-secondary">create new user</a>
 <a href="index.aspx" class="btn btn-secondary">Cancel</a>


</asp:Content>
