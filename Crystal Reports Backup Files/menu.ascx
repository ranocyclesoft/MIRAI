<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="menu.ascx.vb" Inherits="IBS.menu" %>
<div id="cssmenu">
<ul>
   <li class="active has-sub"><a href="Home.aspx"><span>Home</span></a>
   <ul>
        <li class="active has-sub"><a href="ChangePassword.aspx"><span>Change Password</span></a></li>
        <li class="last"><asp:LinkButton ID="lbLogout" runat="server">LogOut</asp:LinkButton></li>
   </ul>
    <%=BuildUserMenu%>    
</div>