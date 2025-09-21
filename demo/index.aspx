<%@ Page Title="" Language="C#" MasterPageFile="~/master.Master" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="demo.index" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="AdminPanel" runat="server">
    <div class="dashboard-bg">
    <div class="container-fluid px-4 py-4">
    <div class="container-fluid px-4 py-4">
    <div class="d-flex justify-content-between align-items-center mb-4">
      <h3 class="mb-0">Admin Dashboard</h3>
      <div>
        <button class="btn btn-primary btn-sm">Add Property</button>
        <button class="btn btn-outline-secondary btn-sm">Generate Report</button>
      </div>
    </div>

      <%--  <--4 cards add kia hn-->--%>
         <div class="row g-3 mb-4">
          <div class="col-md-3">
        <div class="card shadow-sm p-3">
          <div class="d-flex justify-content-between">
            <div>
              <div class="small-text">Total Properties</div>

               <asp:Label ID="lblTotalProperties" runat="server" CssClass="h4 text-primary"></asp:Label> 

            </div>
            <div class="fs-3 text-primary">🏠</div>
          </div>
          <div class="small-text mt-2">Updated just now</div>
        </div>
      </div>
      <div class="col-md-3">
        <div class="card shadow-sm p-3">
          <div class="d-flex justify-content-between">
            <div>
              <div class="small-text">Total Owners</div>

               <asp:Label ID="lblTotalOwners" runat="server" CssClass="h4 text-primary"></asp:Label> 

            </div>
            <div class="fs-3 text-success">👤</div>
          </div>
          <div class="small-text mt-2">Active</div>
        </div>
      </div>
      <div class="col-md-3">
        <div class="card shadow-sm p-3">
          <div class="d-flex justify-content-between">
            <div>
            <div class="small-text">Rotal Rentee</div>

            <asp:Label ID="lblTotalRenter" runat="server" CssClass="h4 text-primary"></asp:Label> 

            </div>

            <div class="fs-3 text-warning">🧑‍🎓</div>
          </div>
          <div class="small-text mt-2">Currently Renting</div>
        </div>
      </div>
      <div class="col-md-3">
        <div class="card shadow-sm p-3">
          <div class="d-flex justify-content-between">
            <div>
              <div class="small-text">This Month Rent</div>
                 <asp:Label ID="payment" runat="server" CssClass="h4 text-primary"></asp:Label> 

            </div>
            <div class="fs-3 text-danger">💰</div>
          </div>
          <div class="small-text mt-2">Collected so far</div>
        </div>
      </div>
    </div>   
    </div>  
     <div class="card shadow-sm p-3">
          <div class="mb-2"><strong>Quick Actions</strong></div>
          <div class="d-flex flex-column gap-2">
           <a href="AddProperty.aspx" class="btn btn-outline-primary btn-sm">Add New Property</a> 
               <a href="Residents.aspx" class="btn btn-outline-primary btn-sm">Add New Resident </a>  
            <button class="btn btn-outline-warning btn-sm">Send Reminder</button>
            <button class="btn btn-outline-secondary btn-sm">Export Report</button>
              </div>
         </div>
   <%-- <a href="AddProperty.aspx" ></a>
    <a href="Resident.aspx"></a>--%>

    </div>
</div>
        </asp:Panel>
</asp:Content>
