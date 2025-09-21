<%@ Page Title="" Language="C#" MasterPageFile="~/master.Master" AutoEventWireup="true" CodeBehind="ownerList.aspx.cs" Inherits="demo.ownerList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

      <h3>
        list of onwers
    </h3>

    <div>
    <input type ="text" id="onwerList"  placeholder="search by Name, Adress.........." />
        </div>
    <div>
        <asp:Button ID="Button1" runat="server" Text="search" />
    </div>

    <asp:GridView ID="GridView3" runat="server"
     AutoGenerateColumns="False"
     CssClass="table table-bordered table-hover"
     HeaderStyle-BackColor="#343a40"
     HeaderStyle-ForeColor="White"
     GridLines="Both"
      DataKeyNames="id"
OnRowEditing="GridView3_RowEditing"
OnRowUpdating="GridView3_RowUpdating"
OnRowCancelingEdit="GridView3_RowCancelingEdit">
            

     <Columns>
     <asp:BoundField DataField="id" HeaderText="ID" ReadOnly="True" />
  
     <asp:BoundField DataField="ownername" HeaderText="Owner Name" />
     <asp:BoundField DataField="Padress" HeaderText="Address" />
     <asp:CommandField ShowEditButton="True" />
 </Columns>
</asp:GridView>
     <a href="index.aspx" class="btn btn-secondary">Cancel</a>




</asp:Content>