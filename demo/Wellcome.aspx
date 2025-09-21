<%@ Page Title="" Language="C#" MasterPageFile="~/master.Master" AutoEventWireup="true" CodeBehind="Wellcome.aspx.cs" Inherits="demo.Wellcome" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div id="carouselExampleIndicators" class="carousel slide">
  <div id="carouselExampleAutoplaying" class="carousel slide" data-bs-ride="carousel">
 <div id="carouselExample" class="carousel slide">
  <div class="carousel-inner">
    <div class="carousel-item active">
      <img src="Pics/real.jpg" class="d-block w-100" alt="Home" style="height:500px; object-fit:cover; object-position:center;">
    </div>
  </div>
      <div class="position-absolute top-50 start-50 translate-middle bg-light p-4 rounded shadow" style="min-width:300px; opacity: 0.95;">
    <h4 class="text-center mb-3">Admin Login</h4>
    <form method="post" action="AdminLogin.aspx">
      <div class="mb-3">
        <label class="form-label">Username</label>
        <input type="text" class="form-control" name="username" required>
      </div>
      <div class="mb-3">
        <label class="form-label">Password</label>
        <input type="password" class="form-control" name="password" required>
      </div>
      <button type="submit" class="btn btn-primary w-100">Login</button>
    </form>
  </div>
</div>
      
     </div>
      </div>
   

  
   
    

</asp:Content>
