<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="home.aspx.cs" Inherits="demo.home" %>

<%--<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="demo.Home" %>--%>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Login</title>
    <!-- Bootstrap CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div id="carouselExample" class="carousel slide position-relative">
            <div class="carousel-inner">
                <div class="carousel-item active">
                    <img src="Pics/real2.jpg" class="d-block w-100" alt="Home"
                         style="height:100vh; object-fit:cover; object-position:center;">
                </div>
            </div>

            <!-- Login Form Overlay -->
            <div class="position-absolute top-50 start-50 translate-middle bg-light p-4 rounded shadow"
                 style="min-width:300px; opacity: 0.95;">
                <h4 class="text-center mb-3">Admin Login</h4>
                <div class="mb-3">
                    <label class="form-label">Username</label>
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" required="required"></asp:TextBox>
                </div>  
                <div class="mb-3">
                    <label class="form-label">Password</label>
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" required="required"></asp:TextBox>
             </div>

<%-- <asp:DropDownList ID="ddlUserType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlUserType_SelectedIndexChanged">
    <asp:ListItem Text="Select User Type" Value=""></asp:ListItem>
    <asp:ListItem Text="Admin" Value="Admin"></asp:ListItem>
    <asp:ListItem Text="Customer" Value="Customer"></asp:ListItem>
</asp:DropDownList>--%>

                <div>
                <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-primary w-100" OnClick ="btnLogin_Click"  />
                    </div>
            </div>
            
     </div>
        
    </form>

    <!-- Bootstrap JS -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
